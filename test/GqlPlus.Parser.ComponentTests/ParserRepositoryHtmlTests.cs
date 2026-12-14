namespace GqlPlus;

[Trait("Generate", "Html")]
public class ParserRepositoryHtmlTests(ComponentFixture<ParserTestServices> fixture)
  : IClassFixture<ComponentFixture<ParserTestServices>>
{
  [Fact]
  public void CommonParsers()
    => ParserRepoWrapper.WriteTree("Common", fixture);

  [Fact]
  public void OperationParsers()
    => ParserRepoWrapper.WriteTree("Operation", fixture);

  [Fact]
  public void SchemaParsers()
    => ParserRepoWrapper.WriteTree("Schema", fixture);
}
