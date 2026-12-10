using GqlPlus.Generating;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class GeneratorRepositoryHtmlTests(ITestOutputHelper outputHelper)
{
  [Fact]
  public void Generators()
    => GeneratorRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(), b => b.AddSchemaGenerators());
}
