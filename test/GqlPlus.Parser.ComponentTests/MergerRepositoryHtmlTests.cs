namespace GqlPlus;

[Trait("Generate", "Html")]
public class MergerRepositoryHtmlTests(ComponentFixture<MergerTestServices> fixture)
  : IClassFixture<ComponentFixture<MergerTestServices>>
{
  [Fact]
  public void Mergers()
    => MergerRepoWrapper.WriteTree(fixture);
}
