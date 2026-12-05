using System.Text;
using Keryx.Analyzers.Behaviors;
using Keryx.Analyzers.Handlers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Keryx.Analyzers;

/// <summary>
///     Generates the other half of every handler class (constructor, invoker, <c>[KeryxHandler]</c> manifest entry), the assembly's
///     <c>[assembly: KeryxManifest]</c> (ADR 0001, Handlers and Manifest), and, into every partial behavior class whose open request
///     behavior method it can rewrite, that method for requests with no response (<see cref="BehaviorCopyPlan" />). Runs in every project that references Keryx. It never reports
///     diagnostics: it skips handlers the analyzers reject, and it emits nothing below C# 14 (KRX022).
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class HandlerGenerator : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var languageVersion = context
                             .ParseOptionsProvider.Select(static (options, _) => options is CSharpParseOptions { LanguageVersion: >= KeryxSymbols.MinimumLanguageVersion })
                             .WithTrackingName(TrackingNames.LanguageVersion);

        // Whether the compilation references a Keryx that has the manifest attributes, and whether it has [Experimental] for the generated
        // members.
        var compilationSettings = context
                                 .CompilationProvider.Select(
                                      static (compilation, _) => (
                                          Enabled: KeryxSymbols.Create(compilation) is { KeryxManifestAttribute: not null },
                                          Experimental: HandlerEmitter.ExperimentalMarker(compilation))
                                  )
                                 .WithTrackingName(TrackingNames.CompilationSettings);

        var isHost = context
                    .AnalyzerConfigOptionsProvider.Select(static (options, _) => KeryxBuildProperties.IsHost(options.GlobalOptions))
                    .WithTrackingName(TrackingNames.HostProperty);

        var settings = compilationSettings
                      .Combine(isHost)
                      .WithTrackingName(TrackingNames.HandlerCompilationAndHost)
                      .Combine(languageVersion)
                      .WithTrackingName(TrackingNames.HandlerSettingsInputs)
                      .Select(static (inputs, _) => new HandlerGeneratorSettings(inputs.Left.Left.Enabled && inputs.Right, inputs.Left.Right, inputs.Left.Left.Experimental))
                      .WithTrackingName(TrackingNames.HandlerSettings);

        var handlers = context
                      .SyntaxProvider.CreateSyntaxProvider(
                           static (node, _) => HandlerModelFactory.IsCandidateSyntax(node),
                           static (syntaxContext, cancellationToken) => HandlerModelFactory.Create(syntaxContext, cancellationToken)
                       )
                      .WithTrackingName(TrackingNames.HandlerCandidates)
                      .Where(static model => model is not null)
                      .WithTrackingName(TrackingNames.HandlerModels)
                      .Select(static (model, _) => model!)
                      .WithTrackingName(TrackingNames.Handlers);

        var sources = handlers.Combine(settings).WithTrackingName(TrackingNames.HandlerSources);

        context.RegisterSourceOutput(
            sources,
            static (production, pair) =>
            {
                var (model, generatorSettings) = pair;
                if (generatorSettings.Enabled && HandlerEmitter.Emit(model, generatorSettings.IsHost, generatorSettings.Experimental) is { } source)
                {
                    production.AddSource(model.HintName, source);
                }

            }
        );

        // The request behavior method for requests with no response, written from each partial behavior class's open method with a
        // response (ADR 0001, Requests with no response).
        var copies = context
                    .SyntaxProvider.ForAttributeWithMetadataName(
                         KnownTypeNames.RequestBehaviorAttribute,
                         static (node, _) => node is ClassDeclarationSyntax,
                         static (attributeContext, cancellationToken) => BehaviorCopyModel.Create(attributeContext, cancellationToken)
                     )
                    .Where(static model => model is not null)
                    .Select(static (model, _) => model!)
                    .WithTrackingName(TrackingNames.BehaviorCopies);

        context.RegisterSourceOutput(
            copies.Combine(settings).WithTrackingName(TrackingNames.BehaviorCopySources),
            static (production, pair) =>
            {
                if (pair.Right.Enabled)
                {
                    production.AddSource(pair.Left.HintName, SourceText.From(pair.Left.Source, Encoding.UTF8));
                }
            }
        );

        context.RegisterSourceOutput(
            settings,
            static (production, generatorSettings) =>
            {
                if (generatorSettings.Enabled)
                {
                    production.AddSource(HandlerEmitter.ManifestHintName, HandlerEmitter.Manifest());
                }
            }
        );
    }
}
