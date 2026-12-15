using GqlPlus.Matching;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class MatcherRepositoryHtmlTests(ComponentFixture<MatcherTestServices> fixture)
  : IClassFixture<ComponentFixture<MatcherTestServices>>
{
  [Fact]
  public void Matchers()
    => MatcherRepoWrapper.WriteTree(fixture);
}
