// Writes the dispatch-scaling benchmark subjects (owner decision 54): hosts with 20, 50, 100 and 1,000 distinct sealed request types, each
// with its own synchronous handler doing the same work (Value * 2), so only the dispatch differs. Every size is its own compilation per
// library (test/benchmark-subjects/Keryx.Benchmarks.Dispatch{N}.*), because what a source generator emits depends on how many requests
// the assembly has (Keryx: a type-pattern switch up to DispatchThreshold, 32, a FrozenDictionary index switch above it). It also writes
// the project files, the benchmark runner's references to them (test/Keryx.Benchmarks/DispatchScaleSubjects.props) and the comparison
// scenarios (test/Keryx.Benchmarks/Comparison/DispatchScaleBenchmarks.cs), and checks that Keryx.slnx lists every project. Run it from
// anywhere in the repository after changing it, and commit what it writes:
//   dotnet run --file test/benchmark-subjects/GenerateDispatchScale.cs
// With --check it writes nothing and fails when a file differs from what it would write, or when a Keryx.Benchmarks.Dispatch* folder has a
// .cs or .csproj file (or is a whole project) the script does not write (CI's benchmark Dry job runs it that way); without it, it deletes
// those. Either way it fails when Keryx.slnx misses a subject project or lists a Dispatch project the script does not write.
using System.Text;

int[] sizes = [20, 50, 100, 1000];
var check = args is ["--check"];
if (args.Length > 0 && !check)
{
    Console.Error.WriteLine("Usage: dotnet run --file test/benchmark-subjects/GenerateDispatchScale.cs [-- --check]");
    return 2;
}

var root = FindRepositoryRoot(Environment.CurrentDirectory);
var subjects = Path.Combine(root, "test", "benchmark-subjects");
var outputs = new List<(string Path, string Text)>();
foreach (var n in sizes)
{
    foreach (var library in Libraries.All)
    {
        var project = Project(n, library);
        var folder = Path.Combine(subjects, project);
        outputs.Add((Path.Combine(folder, project + ".csproj"), ProjectFile(n, library)));
        outputs.Add((Path.Combine(folder, "Dispatch.cs"), Source(n, library)));
        if (library == Libraries.ZeroAlloc)
        {
            outputs.Add((Path.Combine(folder, "ZeroAllocDispatch.cs"), ZeroAllocDispatch(n)));
        }
    }
}

outputs.Add((Path.Combine(root, "test", "Keryx.Benchmarks", "DispatchScaleSubjects.props"), References(sizes)));
outputs.Add((Path.Combine(root, "test", "Keryx.Benchmarks", "Comparison", "DispatchScaleBenchmarks.cs"), Benchmarks(sizes)));

var stale = 0;
foreach (var (path, text) in outputs)
{
    var relative = Path.GetRelativePath(root, path);
    var current = File.Exists(path) ? File.ReadAllText(path) : null;
    if (current == text)
    {
        continue;
    }

    stale++;
    if (check)
    {
        Console.Error.WriteLine($"{relative} differs from what GenerateDispatchScale.cs writes; run the script and commit the result.");
        continue;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    Console.WriteLine($"Wrote {relative}");
}

// Files in the subject folders the script does not write: the SDK compiles every .cs file in a project folder, so a hand-added one would
// change the dispatch being measured, and a folder of a size no longer in sizes would keep building. Both are stale: reported (an error)
// under --check, deleted otherwise. bin/ and obj/ are build output and skipped.
var written = outputs.Select(static output => Path.GetFullPath(output.Path)).ToHashSet(StringComparer.Ordinal);
var extra = 0;
foreach (var folder in Directory.EnumerateDirectories(subjects, "Keryx.Benchmarks.Dispatch*").Order(StringComparer.Ordinal))
{
    var relativeFolder = Path.GetRelativePath(root, folder);
    if (!IsGeneratedProject(Path.GetFileName(folder)))
    {
        extra++;
        if (check)
        {
            Console.Error.WriteLine($"{relativeFolder} is not a project GenerateDispatchScale.cs writes; delete it (and its Keryx.slnx entry).");
        }
        else
        {
            Directory.Delete(folder, recursive: true);
            Console.WriteLine($"Deleted {relativeFolder}");
        }

        continue;
    }

    foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
    {
        var inFolder = Path.GetRelativePath(folder, file).Split(Path.DirectorySeparatorChar)[0];
        if (inFolder is "bin" or "obj" || written.Contains(Path.GetFullPath(file)))
        {
            continue;
        }

        if (!file.EndsWith(".cs", StringComparison.Ordinal) && !file.EndsWith(".csproj", StringComparison.Ordinal))
        {
            continue;
        }

        extra++;
        var relative = Path.GetRelativePath(root, file);
        if (check)
        {
            Console.Error.WriteLine($"{relative} is not written by GenerateDispatchScale.cs; delete it, or change the script and run it again.");
        }
        else
        {
            File.Delete(file);
            Console.WriteLine($"Deleted {relative}");
        }
    }
}

// The solution lists every project by hand (the formatters and the IDE work against it); a project it misses is built only through the
// benchmark runner's references, and one it lists that the script does not write is a leftover that keeps building.
var solution = File.ReadAllText(Path.Combine(root, "Keryx.slnx"));
var unlisted = 0;
foreach (var n in sizes)
{
    foreach (var library in Libraries.All)
    {
        var project = Project(n, library);
        if (!solution.Contains($"<Project Path=\"test/benchmark-subjects/{project}/{project}.csproj\" />", StringComparison.Ordinal))
        {
            unlisted++;
            Console.Error.WriteLine($"Keryx.slnx does not list test/benchmark-subjects/{project}/{project}.csproj; add it under /test/benchmark-subjects/.");
        }
    }
}

const string listedPrefix = "<Project Path=\"test/benchmark-subjects/Keryx.Benchmarks.Dispatch";
foreach (var line in solution.Split('\n'))
{
    var entry = line.Trim();
    if (!entry.StartsWith(listedPrefix, StringComparison.Ordinal))
    {
        continue;
    }

    var path = entry["<Project Path=\"".Length..entry.IndexOf('"', "<Project Path=\"".Length)];
    var project = path.Split('/')[2];
    if (!IsGeneratedProject(project) || path != $"test/benchmark-subjects/{project}/{project}.csproj")
    {
        unlisted++;
        Console.Error.WriteLine($"Keryx.slnx lists {path}, which GenerateDispatchScale.cs does not write; remove the entry.");
    }
}

if (stale == 0 && extra == 0 && unlisted == 0)
{
    Console.WriteLine("The dispatch-scaling files are up to date.");
}

return (check && (stale > 0 || extra > 0)) || unlisted > 0 ? 1 : 0;

// Whether project is one of the subject projects the script writes (a size in sizes and a library in Libraries.All).
bool IsGeneratedProject(string project) =>
    sizes.Any(n => Libraries.All.Any(library => Project(n, library) == project));

// The project of library at size n, which is also its namespace.
static string Project(int n, string library) => $"Keryx.Benchmarks.Dispatch{n}.{library}";

// The request type with the 1-based number i: Ping0001 to Ping1000, so the names sort in number order at every size.
static string Ping(int i) => $"Ping{i:D4}";

// What the generic dispatch is, written into the baseline and ZeroAlloc.Mediator's caller-side dispatch: the same shape Keryx's generator
// writes, a type pattern per sealed request type up to the threshold and an exact-type FrozenDictionary lookup with an index switch above.
static bool IndexSwitch(int n) => n > Libraries.DispatchThreshold;

static string Header(string what) =>
    $"""
    // Generated by test/benchmark-subjects/GenerateDispatchScale.cs (owner decision 54); do not edit. Change the script and run it again:
    //   dotnet run --file test/benchmark-subjects/GenerateDispatchScale.cs
    // {what}

    """;

static string ProjectFile(int n, string library)
{
    var w = new Writer();
    w.Line("<Project Sdk=\"Microsoft.NET.Sdk\">");
    w.Depth(1);
    w.Line("<!--");
    w.Line("    Generated by ../GenerateDispatchScale.cs (owner decision 54); do not edit. The dispatch-scaling subject of " + Libraries.Title(library) + " with " + n);
    w.Line("    request types, each with its own handler, in a compilation of its own so its dispatch is what the library does at " + n + " request types.");
    w.Line("-->");
    switch (library)
    {
        case Libraries.KeryxHost:
            w.Line("<PropertyGroup>");
            w.Line("    <KeryxHost>true</KeryxHost>");
            w.Line("</PropertyGroup>");
            w.Line("<ItemGroup>");
            w.Line("    <InternalsVisibleTo Include=\"Keryx.Benchmarks\" />");
            w.Line("</ItemGroup>");
            w.Line("<ItemGroup>");
            w.Line("    <PackageReference Include=\"Microsoft.Extensions.DependencyInjection\" />");
            w.Line("    <ProjectReference Include=\"../../../src/Keryx/Keryx.csproj\" />");
            w.Line("    <ProjectReference Include=\"../../../src/Keryx.Analyzers/Keryx.Analyzers.csproj\" OutputItemType=\"Analyzer\" ReferenceOutputAssembly=\"false\" />");
            w.Line("    <PackageReference Include=\"Specular.Scanning.Sources\" GeneratePathProperty=\"true\" ExcludeAssets=\"all\" PrivateAssets=\"all\" />");
            w.Line("</ItemGroup>");
            w.Line("<Import Project=\"../../../src/Keryx/build/Keryx.props\" />");
            w.Line("<Import");
            w.Line("    Project=\"$(PkgSpecular_Scanning_Sources)/build/Specular.Scanning.Cache.targets\"");
            w.Line(
                "    Condition=\"'$(_SpecularScanningCacheImported)' != 'true' and '$(PkgSpecular_Scanning_Sources)' != '' and Exists('$(PkgSpecular_Scanning_Sources)/build/Specular.Scanning.Cache.targets')\""
            );
            w.Line("/>");
            w.Line("<Import Project=\"../../../src/Keryx/build/Keryx.targets\" />");
            break;
        case Libraries.MediatorScoped or Libraries.MediatorSingleton:
            w.Line("<ItemGroup>");
            w.Line("    <PackageReference Include=\"Mediator.Abstractions\" />");
            w.Line("    <PackageReference Include=\"Mediator.SourceGenerator\" PrivateAssets=\"all\" IncludeAssets=\"runtime; build; native; contentfiles; analyzers\" />");
            w.Line("    <PackageReference Include=\"Microsoft.Extensions.DependencyInjection\" />");
            w.Line("</ItemGroup>");
            break;
        case Libraries.MediatR:
            w.Line("<ItemGroup>");
            w.Line("    <PackageReference Include=\"MediatR\" />");
            w.Line("    <PackageReference Include=\"Microsoft.Extensions.DependencyInjection\" />");
            w.Line("    <PackageReference Include=\"Microsoft.Extensions.Logging\" />");
            w.Line("</ItemGroup>");
            break;
        case Libraries.ZeroAlloc:
            w.Line("<PropertyGroup>");
            w.Line("    <!-- ZAM003 (request is a class): every subject sends the same sealed record class requests, as Keryx.Benchmarks.ZeroAllocMediator. -->");
            w.Line("    <NoWarn>$(NoWarn);ZAM003</NoWarn>");
            w.Line("</PropertyGroup>");
            w.Line("<ItemGroup>");
            w.Line("    <InternalsVisibleTo Include=\"Keryx.Benchmarks\" />");
            w.Line("</ItemGroup>");
            w.Line("<ItemGroup>");
            w.Line("    <PackageReference Include=\"ZeroAlloc.Mediator\" />");
            w.Line("    <PackageReference Include=\"ZeroAlloc.Mediator.Generator\" PrivateAssets=\"all\" IncludeAssets=\"runtime; build; native; contentfiles; analyzers\" />");
            w.Line("    <PackageReference Include=\"Microsoft.Extensions.DependencyInjection\" />");
            w.Line("</ItemGroup>");
            break;
    }

    w.Depth(0);
    w.Line("</Project>");
    return w.ToString();
}

static string Source(int n, string library) =>
    library switch
    {
        Libraries.Baseline => Baseline(n),
        Libraries.KeryxHost => Keryx(n),
        Libraries.MediatorScoped => Mediator(n, "MediatorScoped", "Scoped"),
        Libraries.MediatorSingleton => Mediator(n, "MediatorSingleton", "Singleton"),
        Libraries.MediatR => MediatR(n),
        _ => ZeroAlloc(n),
    };

static string Baseline(int n)
{
    var w = new Writer();
    w.Raw(
        Header(
            $"The direct-call floor of DispatchScale{n}: {n} request types, a static handler each, and a hand-written dispatch on the request's\n"
          + "// runtime type that calls the handlers directly, written the way Keryx's generator writes its generic Send (ADR 0001, Generic entry\n"
          + (IndexSwitch(n)
                ? "// points) above DispatchThreshold: an exact-type FrozenDictionary<Type, int> lookup that is not inlined, then a switch on the index."
                : "// points) up to DispatchThreshold: a switch statement with a type pattern per sealed request type.")
        )
    );
    w.Line("using Keryx.Benchmarks.Common;");
    if (IndexSwitch(n))
    {
        w.Line("using System.Collections.Frozen;");
    }

    w.Line("using System.Runtime.CompilerServices;");
    w.Blank();
    w.Line($"namespace {Project(n, Libraries.Baseline)};");
    w.Blank();
    for (var i = 1; i <= n; i++)
    {
        w.Line($"public sealed record {Ping(i)}(int Value);");
    }

    w.Blank();
    w.Line("/// <summary>");
    w.Line("///     The handlers and their dispatch. The handlers are not inlined, as Keryx's dispatch arms are not (ADR 0001, Generic entry points): a");
    w.Line("///     handler inlined into <see cref=\"Send\" /> would put its <see cref=\"ValueTask{TResult}\" /> in <see cref=\"Send\" />'s frame, one per");
    w.Line("///     request type, which the prolog of every call zeroes, and keep the arm from being a tail call.");
    w.Line("/// </summary>");
    w.Line("public static class Handlers");
    w.Open();
    Dispatch(
        w,
        n,
        "///     Calls the handler of <paramref name=\"request\" />'s runtime type: the floor of the dispatch-scaling scenarios, what a hand-written\n"
      + "///     dispatch over these types costs.",
        "public static ValueTask<int> Send(object request)",
        static request => $"Handle({request})"
    );
    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line("[MethodImpl(MethodImplOptions.NoInlining)]");
        w.Line($"public static ValueTask<int> Handle({Ping(i)} request)");
        w.Open();
        w.Line($"Probe.Hit({i});");
        w.Line("return new(request.Value * 2);");
        w.Close();
    }

    w.Close();
    Requests(w, "object", n);
    return w.ToString();
}

// The hand-written generic dispatch of the baseline and of ZeroAlloc.Mediator's caller side: the shape Keryx's generator writes (ADR 0001,
// Generic entry points), a switch statement with one return per section, a type pattern per sealed request type up to the threshold and an
// exact-type FrozenDictionary<Type, int> lookup that is not inlined, with a switch on the index, above it. arm gets the request expression
// as its exact type. Writes the table, the method and the lookup.
static void Dispatch(Writer w, int n, string summary, string signature, Func<string, string> arm)
{
    if (IndexSwitch(n))
    {
        w.Line("/// <summary>Every request type, mapped to its position in the dispatch switch.</summary>");
        w.Line("private static readonly FrozenDictionary<Type, int> RequestIndex = new KeyValuePair<Type, int>[]");
        w.Open();
        for (var i = 1; i <= n; i++)
        {
            w.Line($"new(typeof({Ping(i)}), {i - 1}),");
        }

        w.Depth(w.CurrentDepth - 1);
        w.Line("}.ToFrozenDictionary();");
        w.Blank();
    }

    w.Line("/// <summary>");
    w.Raw(Indent(w, summary) + "\n");
    w.Line("/// </summary>");
    w.Line(signature);
    w.Open();
    if (IndexSwitch(n))
    {
        w.Line("var requestType = request.GetType();");
        w.Line("switch (IndexOf(requestType))");
        w.Open();
        for (var i = 1; i <= n; i++)
        {
            w.Line($"case {i - 1}: return {arm($"Unsafe.As<{Ping(i)}>(request)")};");
        }

        w.Line("default: throw NoHandler(requestType);");
        w.Close();
    }
    else
    {
        w.Line("switch (request)");
        w.Open();
        for (var i = 1; i <= n; i++)
        {
            w.Line($"case {Ping(i)} r: return {arm("r")};");
        }

        w.Line("default: throw NoHandler(request.GetType());");
        w.Close();
    }

    w.Close();
    if (IndexSwitch(n))
    {
        w.Blank();
        w.Line("/// <summary>The position of <paramref name=\"type\" /> in the switch, or -1; not inlined, as Keryx's lookup is not.</summary>");
        w.Line("[MethodImpl(MethodImplOptions.NoInlining)]");
        w.Line("private static int IndexOf(Type type) => RequestIndex.TryGetValue(type, out var index) ? index : -1;");
    }

    w.Blank();
    w.Line("/// <summary>");
    w.Line("///     The exception for a type with no handler; not inlined, as Keryx's is not: its interpolated string's handler is an address-taken local,");
    w.Line("///     which in the dispatching method would keep every arm from being a tail call.");
    w.Line("/// </summary>");
    w.Line("[MethodImpl(MethodImplOptions.NoInlining)]");
    w.Line("private static InvalidOperationException NoHandler(Type type) => new($\"No handler for {type}.\");");

    static string Indent(Writer w, string text) =>
        string.Join("\n", text.Split('\n').Select(line => new string(' ', w.CurrentDepth * 4) + line));
}

static string Keryx(int n)
{
    var w = new Writer();
    w.Raw(
        Header(
            $"The Keryx host of DispatchScale{n}: {n} request types, a static handler each. Its generated generic Send is "
          + (IndexSwitch(n)
                ? "the FrozenDictionary index\n// switch (above DispatchThreshold, 32)."
                : "the type-pattern switch\n// (up to DispatchThreshold, 32).")
        )
    );
    w.Line("using Keryx.Benchmarks.Common;");
    w.Line("using Microsoft.Extensions.DependencyInjection;");
    w.Blank();
    w.Line($"namespace {Project(n, Libraries.KeryxHost)};");
    w.Blank();
    for (var i = 1; i <= n; i++)
    {
        w.Line($"public sealed record {Ping(i)}(int Value) : IRequest<int>;");
    }

    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line($"public static partial class {Ping(i)}Handler");
        w.Open();
        w.Line($"private static ValueTask<int> Handle({Ping(i)} request)");
        w.Open();
        w.Line($"Probe.Hit({i});");
        w.Line("return new(request.Value * 2);");
        w.Close();
        w.Close();
    }

    Requests(w, "IRequest<int>", n);
    w.Blank();
    w.Line("/// <summary>Registers this host's generated mediator (scoped). The handlers are static and need no registration.</summary>");
    w.Line("public static class KeryxDispatchSetup");
    w.Open();
    w.Line("public static IServiceCollection AddKeryxDispatchBenchmarks(this IServiceCollection services) => services.AddKeryx();");
    w.Close();
    return w.ToString();
}

// Mediator (martinothamar): one project per lifetime, because the generator reads it from the AddMediator call at compile time.
static string Mediator(int n, string library, string lifetime)
{
    var w = new Writer();
    w.Raw(Header($"Mediator 3.0.2 with the {lifetime.ToLowerInvariant()} lifetime, DispatchScale{n}: {n} request types, a handler class each."));
    w.Line("using Keryx.Benchmarks.Common;");
    w.Line("using Mediator;");
    w.Line("using Microsoft.Extensions.DependencyInjection;");
    w.Blank();
    w.Line($"namespace {Project(n, library)};");
    w.Blank();
    for (var i = 1; i <= n; i++)
    {
        w.Line($"public sealed record {Ping(i)}(int Value) : IRequest<int>;");
    }

    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line($"public sealed class {Ping(i)}Handler : IRequestHandler<{Ping(i)}, int>");
        w.Open();
        w.Line($"public ValueTask<int> Handle({Ping(i)} request, CancellationToken cancellationToken)");
        w.Open();
        w.Line($"Probe.Hit({i});");
        w.Line("return new(request.Value * 2);");
        w.Close();
        w.Close();
    }

    Requests(w, "IRequest<int>", n);
    w.Blank();
    w.Line($"/// <summary>Registers this assembly's generated mediator with the {lifetime.ToLowerInvariant()} lifetime.</summary>");
    w.Line($"public static class {library}DispatchSetup");
    w.Open();
    w.Line($"public static IServiceCollection Add{library}DispatchBenchmarks(this IServiceCollection services) =>");
    w.Line("    // The generator reads these options from this call at compile time.");
    w.Line("    services.AddMediator(");
    w.Line("        static (MediatorOptions options) =>");
    w.Line("        {");
    w.Line($"            options.Namespace = \"{Project(n, library)}\";");
    w.Line($"            options.ServiceLifetime = ServiceLifetime.{lifetime};");
    w.Line("        }");
    w.Line("    );");
    w.Close();
    return w.ToString();
}

static string MediatR(int n)
{
    var w = new Writer();
    w.Raw(Header($"MediatR 15.0.0, DispatchScale{n}: {n} request types, a handler class each, registered by assembly scanning."));
    w.Line("using Keryx.Benchmarks.Common;");
    w.Line("using MediatR;");
    w.Line("using Microsoft.Extensions.DependencyInjection;");
    w.Line("using Microsoft.Extensions.Logging;");
    w.Blank();
    w.Line($"namespace {Project(n, Libraries.MediatR)};");
    w.Blank();
    for (var i = 1; i <= n; i++)
    {
        w.Line($"public sealed record {Ping(i)}(int Value) : IRequest<int>;");
    }

    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line($"public sealed class {Ping(i)}Handler : IRequestHandler<{Ping(i)}, int>");
        w.Open();
        w.Line($"public Task<int> Handle({Ping(i)} request, CancellationToken cancellationToken)");
        w.Open();
        w.Line($"Probe.Hit({i});");
        w.Line("return Task.FromResult(request.Value * 2);");
        w.Close();
        w.Close();
    }

    Requests(w, "IRequest<int>", n);
    w.Blank();
    w.Line("/// <summary>Registers MediatR with this assembly's handlers, without a license key.</summary>");
    w.Line("public static class MediatRDispatchSetup");
    w.Open();
    w.Line("/// <summary>MediatR logs a license notice under this category when no key is set; benchmarking without a key is allowed.</summary>");
    w.Line("public const string LicenseLogCategory = \"LuckyPennySoftware.MediatR.License\";");
    w.Blank();
    w.Line("public static IServiceCollection AddMediatRDispatchBenchmarks(this IServiceCollection services)");
    w.Open();
    w.Line("services.AddLogging(static logging => logging.AddFilter(LicenseLogCategory, LogLevel.None));");
    w.Line($"return services.AddMediatR(static configuration => configuration.RegisterServicesFromAssemblyContaining<{Ping(1)}>());");
    w.Close();
    w.Close();
    return w.ToString();
}

static string ZeroAlloc(int n)
{
    var w = new Writer();
    w.Raw(
        Header(
            $"ZeroAlloc.Mediator 7.0.1, DispatchScale{n}: {n} request types, a handler class each. Its IMediator has no generic Send (one overload\n"
          + "// per request type, chosen at compile time), so ZeroAllocDispatch picks the overload from the request's runtime type with the baseline's\n"
          + "// dispatch (open-questions OQ-86)."
        )
    );
    w.Line("using Keryx.Benchmarks.Common;");
    w.Line("using Microsoft.Extensions.DependencyInjection;");
    w.Line("using ZeroAlloc.Mediator;");
    w.Blank();
    w.Line($"namespace {Project(n, Libraries.ZeroAlloc)};");
    w.Blank();
    for (var i = 1; i <= n; i++)
    {
        w.Line($"public sealed record {Ping(i)}(int Value) : IRequest<int>;");
    }

    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line($"public sealed class {Ping(i)}Handler : IRequestHandler<{Ping(i)}, int>");
        w.Open();
        w.Line($"public ValueTask<int> Handle({Ping(i)} request, CancellationToken ct)");
        w.Open();
        w.Line($"Probe.Hit({i});");
        w.Line("return new(request.Value * 2);");
        w.Close();
        w.Close();
    }

    Requests(w, "IRequest<int>", n);
    w.Blank();
    w.Line("/// <summary>");
    w.Line("///     Registers this assembly's generated <c>IMediator</c> and handlers with ZeroAlloc.Mediator's defaults (transient). The generated");
    w.Line("///     <c>AddMediator()</c> is internal, so it is called from here.");
    w.Line("/// </summary>");
    w.Line("public static class ZeroAllocDispatchSetup");
    w.Open();
    w.Line("public static IServiceCollection AddZeroAllocDispatchBenchmarks(this IServiceCollection services) => services.AddMediator().Services;");
    w.Close();
    return w.ToString();
}

// ZeroAlloc.Mediator's caller-side dispatch, in a file of its own (the 1,000-type subject would otherwise pass 500 KB in one file).
static string ZeroAllocDispatch(int n)
{
    var w = new Writer();
    w.Raw(
        Header(
            $"ZeroAlloc.Mediator 7.0.1, DispatchScale{n}: the caller-side dispatch its IMediator needs to send a request whose type is known only at\n"
          + "// run time (open-questions OQ-86)."
        )
    );
    if (IndexSwitch(n))
    {
        w.Line("using System.Collections.Frozen;");
    }

    w.Line("using System.Runtime.CompilerServices;");
    w.Line("using ZeroAlloc.Mediator;");
    w.Blank();
    w.Line($"namespace {Project(n, Libraries.ZeroAlloc)};");
    w.Blank();
    w.Line("/// <summary>");
    w.Line("///     Sends a request through the generated <c>IMediator</c>, which has an overload per request type and no generic <c>Send</c>: the");
    w.Line("///     baseline's dispatch (<c>Handlers.Send</c>), each arm calling <c>IMediator</c>'s overload in a method that is not inlined, as the");
    w.Line("///     baseline's handlers are not (an inlined arm's <see cref=\"ValueTask{TResult}\" /> would sit in the dispatching method's frame, one per");
    w.Line("///     request type, zeroed on every call). Internal, as the generated <c>IMediator</c> is.");
    w.Line("/// </summary>");
    w.Line("internal static class ZeroAllocDispatch");
    w.Open();
    Dispatch(
        w,
        n,
        "///     Sends <paramref name=\"request\" /> through <paramref name=\"mediator\" />'s overload for its runtime type.",
        "public static ValueTask<int> Send(IMediator mediator, IRequest<int> request)",
        static request => $"Send(mediator, {request})"
    );
    for (var i = 1; i <= n; i++)
    {
        w.Blank();
        w.Line("[MethodImpl(MethodImplOptions.NoInlining)]");
        w.Line($"private static ValueTask<int> Send(IMediator mediator, {Ping(i)} request) => mediator.Send(request);");
    }

    w.Close();
    return w.ToString();
}

// Creates the request of the 1-based handler number: the benchmark builds its sequence from these, the same numbers for every library.
static void Requests(Writer w, string type, int n)
{
    w.Blank();
    w.Line("/// <summary>Creates the request whose handler has the 1-based number <paramref name=\"handler\" /> (Ping0001 is 1).</summary>");
    w.Line("public static class Requests");
    w.Open();
    w.Line($"public static {type} Create(int handler, int value) =>");
    w.Line("    handler switch");
    w.Line("    {");
    for (var i = 1; i <= n; i++)
    {
        w.Line($"        {i} => new {Ping(i)}(value),");
    }

    w.Line("        _ => throw new ArgumentOutOfRangeException(nameof(handler), handler, null),");
    w.Line("    };");
    w.Close();
}

static string References(int[] sizes)
{
    var w = new Writer();
    w.Line("<Project>");
    w.Depth(1);
    w.Line("<!--");
    w.Line("    Generated by ../benchmark-subjects/GenerateDispatchScale.cs (owner decision 54); do not edit. The dispatch-scaling subjects, one project");
    w.Line("    per library and size. ZeroAlloc.Mediator's generated types are internal and have the same names in every assembly, so each of its");
    w.Line("    projects comes in under an extern alias of its own.");
    w.Line("-->");
    w.Line("<ItemGroup>");
    foreach (var n in sizes)
    {
        foreach (var library in Libraries.All)
        {
            var project = Project(n, library);
            var alias = library == Libraries.ZeroAlloc ? $" Aliases=\"{ZeroAllocAlias(n)}\"" : "";
            w.Line($"    <ProjectReference Include=\"..\\benchmark-subjects\\{project}\\{project}.csproj\"{alias} />");
        }
    }

    w.Line("</ItemGroup>");
    w.Depth(0);
    w.Line("</Project>");
    return w.ToString();
}

static string ZeroAllocAlias(int n) => $"ZeroAllocDispatch{n}";

// The comparison scenarios: one class per size, each library's generic entry point sending the next request of the shared sequence.
static string Benchmarks(int[] sizes)
{
    var w = new Writer();
    foreach (var n in sizes)
    {
        w.Line($"extern alias {ZeroAllocAlias(n)};");
    }

    w.Raw(
        Header(
            "The dispatch-scaling scenarios: Send of a sequence of 1,024 requests over N request types (DispatchSequence), the same sequence for\n"
          + "// every library at each N, through each library's generic entry point, from the long-lived scope, to synchronous handlers."
        )
    );
    w.Line("using BenchmarkDotNet.Attributes;");
    w.Line("using Microsoft.Extensions.DependencyInjection;");
    foreach (var n in sizes)
    {
        w.Line($"using B{n} = Keryx.Benchmarks.Dispatch{n}.Baseline;");
        w.Line($"using K{n} = Keryx.Benchmarks.Dispatch{n}.KeryxHost;");
        w.Line($"using MR{n} = Keryx.Benchmarks.Dispatch{n}.MediatRHandlers;");
        w.Line($"using MS{n} = Keryx.Benchmarks.Dispatch{n}.MediatorScoped;");
        w.Line($"using MSi{n} = Keryx.Benchmarks.Dispatch{n}.MediatorSingleton;");
        w.Line($"using ZA{n} = {ZeroAllocAlias(n)}::Keryx.Benchmarks.Dispatch{n}.ZeroAllocMediator;");
    }

    w.Blank();
    w.Line("namespace Keryx.Benchmarks.Comparison;");
    foreach (var n in sizes)
    {
        w.Blank();
        w.Line("/// <summary>");
        w.Line($"///     <c>Send</c> of the next of 1,024 requests over {n} request types, a synchronous handler each, through each library's generic entry");
        w.Line($"///     point: {(IndexSwitch(n) ? "above" : "at or below")} Keryx's <c>DispatchThreshold</c> (32), so Keryx's generic <c>Send</c> is "
          + (IndexSwitch(n) ? "the <c>FrozenDictionary</c> index switch." : "the type-pattern switch."));
        w.Line("///     The baseline is the hand-written dispatch of the same shape calling the handlers directly (the floor); ZeroAlloc.Mediator's");
        w.Line("///     <c>IMediator</c> has no generic <c>Send</c>, so its row adds the baseline's dispatch in front of its typed overloads (OQ-86).");
        w.Line("/// </summary>");
        w.Line("[Expect(Result = DispatchSequence.Result, Hits = 1)]");
        w.Line($"public class DispatchScale{n} : DispatchScaleBenchmark");
        w.Open();
        w.Line("private object[] _baseline = null!;");
        w.Line("private IRequest<int>[] _keryx = null!;");
        w.Line("private Mediator.IRequest<int>[] _mediatorScoped = null!;");
        w.Line("private Mediator.IRequest<int>[] _mediatorSingleton = null!;");
        w.Line("private MediatR.IRequest<int>[] _mediatr = null!;");
        w.Line("private ZeroAlloc.Mediator.IRequest<int>[] _zeroAlloc = null!;");
        w.Line("private IMediator _keryxMediator = null!;");
        w.Line("private Mediator.IMediator _mediatorScopedMediator = null!;");
        w.Line("private Mediator.IMediator _mediatorSingletonMediator = null!;");
        w.Line("private MediatR.IMediator _mediatrMediator = null!;");
        w.Line($"private {ZeroAllocAlias(n)}::ZeroAlloc.Mediator.IMediator _zeroAllocMediator = null!;");
        w.Blank();
        w.Line($"internal override int Size => {n};");
        w.Blank();
        w.Line("private protected override void ResolveDispatch(Subjects subjects)");
        w.Open();
        w.Line($"_baseline = Sequence(B{n}.Requests.Create);");
        w.Line($"_keryx = Sequence(K{n}.Requests.Create);");
        w.Line($"_mediatorScoped = Sequence(MS{n}.Requests.Create);");
        w.Line($"_mediatorSingleton = Sequence(MSi{n}.Requests.Create);");
        w.Line($"_mediatr = Sequence(MR{n}.Requests.Create);");
        w.Line($"_zeroAlloc = Sequence(ZA{n}.Requests.Create);");
        w.Line($"_keryxMediator = subjects.Dispatch(Library.KeryxDispatch, K{n}.KeryxDispatchSetup.AddKeryxDispatchBenchmarks(new ServiceCollection()))");
        w.Line("   .GetRequiredService<IMediator>();");
        w.Line(
            $"_mediatorScopedMediator = subjects.Dispatch(Library.MediatorScopedDispatch, MS{n}.MediatorScopedDispatchSetup.AddMediatorScopedDispatchBenchmarks(new ServiceCollection()))"
        );
        w.Line("   .GetRequiredService<Mediator.IMediator>();");
        w.Line("// A singleton, resolved from the root as an application would.");
        w.Line($"_ = subjects.Dispatch(Library.MediatorSingletonDispatch, MSi{n}.MediatorSingletonDispatchSetup.AddMediatorSingletonDispatchBenchmarks(new ServiceCollection()));");
        w.Line("_mediatorSingletonMediator = subjects.Root(Library.MediatorSingletonDispatch).GetRequiredService<Mediator.IMediator>();");
        w.Line("if (!NativeAot.Skips(Library.MediatRDispatch))");
        w.Open();
        w.Line($"_mediatrMediator = subjects.Dispatch(Library.MediatRDispatch, MR{n}.MediatRDispatchSetup.AddMediatRDispatchBenchmarks(new ServiceCollection()))");
        w.Line("   .GetRequiredService<MediatR.IMediator>();");
        w.Close();
        w.Blank();
        w.Line($"_zeroAllocMediator = subjects.Dispatch(Library.ZeroAllocDispatch, ZA{n}.ZeroAllocDispatchSetup.AddZeroAllocDispatchBenchmarks(new ServiceCollection()))");
        w.Line($"   .GetRequiredService<{ZeroAllocAlias(n)}::ZeroAlloc.Mediator.IMediator>();");
        w.Close();
        w.Blank();
        w.Line("[Benchmark(Baseline = true)]");
        w.Line($"public ValueTask<int> Baseline() => B{n}.Handlers.Send(_baseline[Next()]);");
        w.Blank();
        w.Line("[Benchmark]");
        w.Line("public ValueTask<int> Keryx_Generic() => _keryxMediator.Send(_keryx[Next()]);");
        w.Blank();
        w.Line("[Benchmark]");
        w.Line("public ValueTask<int> MediatorScoped_Generic() => _mediatorScopedMediator.Send(_mediatorScoped[Next()]);");
        w.Blank();
        w.Line("[Benchmark]");
        w.Line("public ValueTask<int> MediatorSingleton_Generic() => _mediatorSingletonMediator.Send(_mediatorSingleton[Next()]);");
        w.Blank();
        w.Line("[Benchmark]");
        w.Line("public Task<int> MediatR_Generic() => _mediatrMediator.Send(_mediatr[Next()]);");
        w.Blank();
        w.Line("[Benchmark]");
        w.Line($"public ValueTask<int> ZeroAlloc_IMediator() => ZA{n}.ZeroAllocDispatch.Send(_zeroAllocMediator, _zeroAlloc[Next()]);");
        w.Close();
    }

    return w.ToString();
}

static string FindRepositoryRoot(string start)
{
    for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
    {
        if (File.Exists(Path.Combine(directory.FullName, "Keryx.slnx")))
        {
            return directory.FullName;
        }
    }

    throw new InvalidOperationException($"No Keryx.slnx in {start} or above it: run the script from inside the repository.");
}

/// <summary>The libraries, as the suffix of their project names.</summary>
internal static class Libraries
{
    public const string Baseline = "Baseline";
    public const string KeryxHost = "KeryxHost";
    public const string MediatorScoped = "MediatorScoped";
    public const string MediatorSingleton = "MediatorSingleton";
    public const string MediatR = "MediatRHandlers";
    public const string ZeroAlloc = "ZeroAllocMediator";

    /// <summary>Keryx's HostEmitter.DispatchThreshold: up to this many request types, its generic Send is a type-pattern switch.</summary>
    public const int DispatchThreshold = 32;

    public static readonly string[] All = [Baseline, KeryxHost, MediatorScoped, MediatorSingleton, MediatR, ZeroAlloc];

    public static string Title(string library) =>
        library switch
        {
            Baseline => "the direct-call baseline",
            KeryxHost => "Keryx (a host)",
            MediatorScoped => "Mediator 3.0.2 (scoped lifetime)",
            MediatorSingleton => "Mediator 3.0.2 (singleton lifetime)",
            MediatR => "MediatR 15.0.0",
            _ => "ZeroAlloc.Mediator 7.0.1",
        };
}

/// <summary>C# and MSBuild text with four-space indentation and LF line ends, as the repository's formatter leaves it.</summary>
internal sealed class Writer
{
    private readonly StringBuilder _text = new(1 << 20);

    public int CurrentDepth { get; private set; }

    public void Depth(int depth) => CurrentDepth = depth;

    public void Raw(string text) => _text.Append(text.ReplaceLineEndings("\n"));

    public void Line(string line) => _text.Append(' ', CurrentDepth * 4).Append(line).Append('\n');

    public void Blank() => _text.Append('\n');

    public void Open()
    {
        Line("{");
        CurrentDepth++;
    }

    public void Close()
    {
        CurrentDepth--;
        Line("}");
    }

    public override string ToString() => _text.ToString();
}
