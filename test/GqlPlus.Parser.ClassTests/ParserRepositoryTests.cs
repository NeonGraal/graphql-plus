using System.Diagnostics.CodeAnalysis;
using GqlPlus.Ast.Schema;
using GqlPlus.Factories;
using GqlPlus.Parsing;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class ParserRepositoryTests
  : RepositoryTestBase<IParserRepository>
{
  [Fact]
  [SuppressMessage("Design", "CA1031:Do not catch general exception types")]
  public void ParserFactories()
  {
    // Arrange
    IServiceProvider services = Services();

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
    ParserOne<IAstSchema> schemaParser = Services()
      .GetService<IParserRepository>()
      .ShouldNotBeNull()
      .ParserFor<IAstSchema>();

    IResult<IAstSchema> result = schemaParser.Parse(new Tokenizer(TestSchema), "Test")
        .ShouldNotBeNull();
  }

  protected override void Configure(IServiceCollection services)
    => services.AddParsers(b => b
        .AddCommonParsers()
        .AddSchemaParsers());
  protected override BaseRepositoryBuilder<IParserRepository>? Builder(IServiceProvider services)
    => services.GetService<ParserRepositoryBuilder>();
}
