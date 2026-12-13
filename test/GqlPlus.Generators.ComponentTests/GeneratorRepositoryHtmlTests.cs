using GqlPlus.Generating;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class GeneratorRepositoryHtmlTests(ComponentFixture<GeneratorTestServices> fixture)
  : IClassFixture<ComponentFixture<GeneratorTestServices>>
{
  [Fact]
  public void Generators()
    => GeneratorRepoWrapper.WriteTree(fixture);
}
