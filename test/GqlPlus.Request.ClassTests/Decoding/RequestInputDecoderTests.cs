using GqlPlus.Ast.Operation;
using GqlPlus.Parsing;
using GqlPlus.Parsing.Operation;
using GqlPlus.Result;
using GqlPlus.Token;
using NSubstitute;

namespace GqlPlus.Decoding;

public class RequestInputDecoderTests
{
  [Fact]
  public void Decode_NullInput_ThrowsArgumentNullException()
  {
    (RequestInputDecoder decoder, _) = CreateDecoder();

    Action act = () => decoder.Decode(null!);

    act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("input");
  }

  [Fact]
  public void Decode_ValidInput_UsesParsedCategoryAndIncludesOperationErrors()
  {
    (RequestInputDecoder decoder, IParser<IAstOperation> parser) = CreateDecoder();
    IAstOperation operation = Substitute.For<IAstOperation>();
    IMessages operationErrors = new Messages("operation warning".Warning());
    operation.Category.Returns("ParsedCategory");
    operation.Errors.Returns(operationErrors);
    parser.Parse(Arg.Any<ITokenizer>(), Arg.Any<string>())
      .Returns(operation.Ok());

    DecodedRequest result = decoder.Decode("""
      operation = lookup
      definition = { field }
      """);

    result.ShouldSatisfyAllConditions(
      () => result.Category.ShouldBe("ParsedCategory"),
      () => result.Operation.ShouldBe("lookup"),
      () => result.ParsedOperation.ShouldBeSameAs(operation),
      () => result.Parameters.ShouldBeOfType<GqlpUnit>(),
      () => result.Errors.ShouldContain(operationErrors.Single()));
    parser.Received(1).Parse(Arg.Is<ITokenizer>(tokens => tokens is OperationContext), "Operation");
  }

  [Fact]
  public void Decode_ExplicitCategoryAndNamedParameters_UsesInputCategoryAndBuildsParameterMap()
  {
    (RequestInputDecoder decoder, IParser<IAstOperation> parser) = CreateDecoder();
    IAstOperation operation = Substitute.For<IAstOperation>();
    operation.Category.Returns("ParsedCategory");
    operation.Errors.Returns(Messages.New);
    parser.Parse(Arg.Any<ITokenizer>(), Arg.Any<string>())
      .Returns(operation.Ok());

    DecodedRequest result = decoder.Decode("""
      category = ExplicitCategory
      definition = { field }
      parameters.filter.name = sample
      """);

    result.ShouldSatisfyAllConditions(
      () => result.Category.ShouldBe("ExplicitCategory"),
      () => result.Parameters.ShouldBe(new GqlpMap([
        Field("filter", new GqlpMap([Field("name", "sample".Encode())])),
      ])));
  }

  [Fact]
  public void Decode_SinglePositionalParameter_EncodesParameterAsScalar()
  {
    (RequestInputDecoder decoder, _) = CreateDecoder();

    DecodedRequest result = decoder.Decode("""
      - { field }
      - sample
      """);

    result.Parameters.ShouldBe("sample".Encode());
  }

  [Fact]
  public void Decode_MultiplePositionalParameters_EncodesParametersAsList()
  {
    (RequestInputDecoder decoder, _) = CreateDecoder();
    IGqlpValue first = "first".Encode();
    IGqlpValue second = "second".Encode();

    DecodedRequest result = decoder.Decode("""
      - { field }
      - first
      - second
      """);

    result.Parameters.ShouldBe(new GqlpList([first, second]));
  }

  [Fact]
  public void Decode_ParseFailure_ReturnsNullOperationAndIncludesParseError()
  {
    (RequestInputDecoder decoder, IParser<IAstOperation> parser) = CreateDecoder();
    TokenMessage parseError = new(TokenKind.Start, 0, 1, "", "parse failed");
    parser.Parse(Arg.Any<ITokenizer>(), Arg.Any<string>())
      .Returns(default(IAstOperation).Error(parseError));

    DecodedRequest result = decoder.Decode("{ field }");

    result.ShouldSatisfyAllConditions(
      () => result.ParsedOperation.ShouldBeNull(),
      () => result.Errors.ShouldContain(message => message.Message == "parse failed"));
  }

  private static (RequestInputDecoder Decoder, IParser<IAstOperation> Parser) CreateDecoder()
  {
    IParserRepository parsers = Substitute.For<IParserRepository>();
    IParser<IAstOperation> parser = Substitute.For<IParser<IAstOperation>>();
    parser.Parse(Arg.Any<ITokenizer>(), Arg.Any<string>())
      .Returns(default(IAstOperation).Empty());
    parsers.ParserFor<IAstOperation>(Arg.Any<string>()).Returns(ParserFactory);

    return (new RequestInputDecoder(parsers), parser);

    IParser<IAstOperation> ParserFactory()
      => parser;
  }

  private static KeyValuePair<IGqlpScalar, IGqlpValue> Field(string key, IGqlpValue value)
    => new(new GqlpScalar(key, isIdentifier: true), value);
}
