using System.Diagnostics.CodeAnalysis;
using GqlPlus.Ast.Schema;
using GqlPlus.Ast.Schema.Simple;
using GqlPlus.Merging;
using GqlPlus.Parsing;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class ParserRepositoryTests : SubstituteBase
{
  [Fact]
  public void MergerRepository()
  {
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddMergers(b => { })
      .BuildServiceProvider();

    services.GetService<IMergerRepository>()
        .ShouldNotBeNull()
        .AllMergersFor<IAstEnum>()()
        .ShouldNotBeNull()
        .ShouldBeEmpty();
  }

  [Fact]
  public void MergeDomains()
  {
    // Arrange
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddMergers(b => b.AddSchemaMergers())
      .BuildServiceProvider();

    MergerOne<IAstDomain> merger = services
      .GetService<IMergerRepository>()
      .ShouldNotBeNull()
      .MergerFor<IAstDomain>();

    IAstDomainRegex domainRegex1 = A.ItemRegex("Test1");
    IAstDomainRegex domainRegex2 = A.ItemRegex("Test2");
    IAstDomain domain1 = new AstDomain<DomainRegexAst, IAstDomainRegex>(AstNulls.At, "Test", DomainKind.String, [domainRegex1]);
    IAstDomain domain2 = A.Domain("Test", DomainKind.String, domainRegex2);

    // Act
    IEnumerable<IAstDomain> result = merger.ShouldNotBeNull()
      .Merge([domain1, domain2]);

    result.ShouldHaveSingleItem()
      .ShouldSatisfyAllConditions(
        d => d.Name.ShouldBe("Test"),
        d => d.DomainKind.ShouldBe(DomainKind.String));
  }

  [Fact]
  public void ParserRepository()
  {
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddParsers(b => { })
      .BuildServiceProvider();

    services.GetService<IParserRepository>()
        .ShouldNotBeNull();
  }

  [Fact]
  [SuppressMessage("Design", "CA1031:Do not catch general exception types")]
  public void ParserFactories()
  {
    // Arrange
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddParsers(b => b.AddCommonParsers())
      .BuildServiceProvider();

    ParserRepositoryBuilder builder = services
      .GetService<ParserRepositoryBuilder>()
      .ShouldNotBeNull();

    IParserRepository repository = services
      .GetService<IParserRepository>()
      .ShouldNotBeNull();

    string[] TryFactory(KeyValuePair<Type, Factories.Factory<object, IParserRepository>> factory)
    {
      string typeName = factory.Key.FullTypeName();
      try {
        return factory.Value.Invoke(repository) is null ? ["Factory for " + typeName + " returned null"] : [];
      } catch (Exception ex) {
        return ["Exception invoking factory for type " + typeName + ": " + ex.Message];
      }
    }

    List<string> errors = [.. builder.AllFactories.SelectMany(TryFactory)];

    errors.ShouldBeEmpty();
  }

  private const string TestSchema = """
    domain TestDom { string /test/ }
    dual TestDual { | TestDom }
    """;

  [Fact]
  public void ParseSchema()
  {
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddParsers(b => b
        .AddCommonParsers()
        .AddSchemaParsers())
      .BuildServiceProvider();

    ParserOne<IAstSchema> schemaParser = services
      .GetService<IParserRepository>()
      .ShouldNotBeNull()
      .ParserFor<IAstSchema>();

    IResult<IAstSchema> result = schemaParser.Parse(new Tokenizer(TestSchema), "Test")
        .ShouldNotBeNull();
  }
}
