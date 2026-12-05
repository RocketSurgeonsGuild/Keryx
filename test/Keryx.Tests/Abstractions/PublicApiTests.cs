using PublicApiGenerator;

namespace Keryx.Tests.Abstractions;

public class PublicApiTests
{
    [Test]
    public async Task Keryx_Public_Api_Has_Not_Changed()
    {
        var api = typeof(IRequest).Assembly.GeneratePublicApi(
            new()
            {
                ExcludeAttributes =
                [
                    "System.Runtime.Versioning.TargetFrameworkAttribute",
                    "System.Reflection.AssemblyMetadataAttribute",
                ],
            }
        );

        // Per framework: Kesult is a C# union (its attribute and interface) from .NET 11.
        await Verify(api).UniqueForTargetFrameworkAndVersion();
    }
}
