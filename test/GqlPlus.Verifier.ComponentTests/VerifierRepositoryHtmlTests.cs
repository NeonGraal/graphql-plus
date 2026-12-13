using GqlPlus.Verifying;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class VerifierRepositoryHtmlTests(
  ComponentFixture<SchemaVerifierTestServices> schemas,
  ComponentFixture<OperationVerifierTestServices> operations
) : IClassFixture<ComponentFixture<SchemaVerifierTestServices>>
  , IClassFixture<ComponentFixture<OperationVerifierTestServices>>
{
  [Fact]
  public void OperationVerifiers()
    => VerifierRepoWrapper.WriteTree("Operation", operations);

  [Fact]
  public void SchemaVerifiers()
    => VerifierRepoWrapper.WriteTree("Schema", schemas);
}
