using GqlPlus.Decoding;
using GqlPlus.Encoding;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class CodecRepositoryHtmlTests(ComponentFixture<SchemaCodecTestServices> fixture)
  : IClassFixture<ComponentFixture<SchemaCodecTestServices>>
{
  [Fact]
  public void Decoders()
    => DecoderRepoWrapper.WriteTree(fixture);

  [Fact]
  public void Encoders()
    => EncoderRepoWrapper.WriteTree(fixture);
}
