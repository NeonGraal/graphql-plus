using GqlPlus.Merging;
using GqlPlus.Parsing;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class ParserRepositoryHtmlTests(ITestOutputHelper outputHelper)
{
  [Fact]
  public void CommonParsers()
    => ParserRepoWrapper.WriteTree("Common", outputHelper.ToLoggerFactory(), b => b.AddCommonParsers());

  [Fact]
  public void OperationParsers()
    => ParserRepoWrapper.WriteTree("Operation", outputHelper.ToLoggerFactory(), b => b.AddOperationParsers());

  [Fact]
  public void SchemaParsers()
    => ParserRepoWrapper.WriteTree("Schema", outputHelper.ToLoggerFactory(), b => b.AddSchemaParsers());

  [Fact]
  public void Mergers()
    => MergerRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(), b => b.AddSchemaMergers());
}
