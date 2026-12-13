namespace GqlPlus;

[Trait("Generate", "Html")]
public class ModellerRepositoryHtmlTests(ComponentFixture<ModellerTestServices> fixture)
  : IClassFixture<ComponentFixture<ModellerTestServices>>
{
  [Fact]
  public void Modellers()
    => ModellerRepoWrapper.WriteTree(fixture);
}
