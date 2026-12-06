using GqlPlus.Decoding;
using GqlPlus.Encoding;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class CodecRepositoryHtmlTests(ITestOutputHelper outputHelper)
{
  [Fact]
  public void Decoders()
    => DecoderRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(),
      v => v.AddSchemaDecoders());

  [Fact]
  public void Encoders()
    => EncoderRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(),
      v => v.AddSchemaEncoders());
}
