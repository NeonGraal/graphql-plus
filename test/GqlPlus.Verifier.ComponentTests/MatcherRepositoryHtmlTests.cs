using GqlPlus.Matching;
using GqlPlus.Merging;
using GqlPlus.Verifying;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class MatcherRepositoryHtmlTests(ComponentFixture<MatcherTestServices> fixture)
  : IClassFixture<ComponentFixture<MatcherTestServices>>
{
  [Fact]
  public void Matchers()
    => MatcherRepoWrapper.WriteTree(fixture);
}
