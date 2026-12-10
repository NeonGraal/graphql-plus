using GqlPlus.Ast.Schema;
using GqlPlus.Merging;
using GqlPlus.Parsing;
using GqlPlus.Result;
using GqlPlus.Token;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Xunit;

namespace GqlPlus.Packages;

public class PackageParseTests
{
  private const string Schema = "category { Query }\noutput Query { }\nenum Colour { Red Green }";

  [Fact]
  public void Parse_SchemaFromPackages_HasNoErrors()
  {
    using ServiceProvider services = new ServiceCollection()
      .AddSingleton<ILoggerFactory, NullLoggerFactory>()
      .AddParsers(p => p
        .AddCommonParsers()
        .AddSchemaParsers()
        .AddOperationParsers())
      .AddMergers(b => b.AddSchemaMergers())
      .BuildServiceProvider();

    ParserOne<IAstSchema> parser = services.GetRequiredService<IParserRepository>().ParserFor<IAstSchema>();
    MergerOne<IAstSchema> merger = services.GetRequiredService<IMergerRepository>().MergerFor<IAstSchema>();

    IAstSchema parsed = parser.Parse(new Tokenizer(Schema), "Schema").Required();
    IAstSchema merged = merger.Merge([parsed]).Single();

    merged.Errors.ShouldBeEmpty();
    merged.Declarations.Count().ShouldBe(3);
  }
}
