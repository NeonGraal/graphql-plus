using GqlPlus.Matching;
using GqlPlus.Merging;
using GqlPlus.Verifying;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class VerifierRepositoryHtmlTests(ITestOutputHelper outputHelper)
{
  [Fact]
  public void Matchers()
    => MatcherRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(),
      v => v.AddSchemaMatchers());

  [Fact]
  public void OperationVerifiers()
    => VerifierRepoWrapper.WriteTree("Operation", outputHelper.ToLoggerFactory(),
      v => v.AddOperationVerifiers());

  [Fact]
  public void SchemaVerifiers()
    => VerifierRepoWrapper.WriteTree("Schema", outputHelper.ToLoggerFactory(),
      v => v.AddSchemaVerifiers(),
      m => m.AddSchemaMatchers(),
      m => m.AddSchemaMergers());
}
