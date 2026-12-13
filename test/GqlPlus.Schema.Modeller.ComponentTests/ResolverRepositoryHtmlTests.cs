namespace GqlPlus;

[Trait("Generate", "Html")]
public class ResolverRepositoryHtmlTests(ComponentFixture<ResolverTestServices> fixture)
  : IClassFixture<ComponentFixture<ResolverTestServices>>
{
  [Fact]
  public void Resolvers()
    => ResolverRepoWrapper.WriteTree(fixture);
}
