//HintName: test_all_Dec.gen.cs
// Generated from {CurrentDirectory}all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGuidDecoder : NullDecoder<ItestGuid>
{

  internal static testGuidDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOneDecoder : NullDecoder<testOne>
{
  public string Two { get; set; } = default!;
  public string Three { get; set; } = default!;

  internal static testOneDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testManyDecoder : NullDecoder<ItestMany>
{
  public Guid AsGuid { get; set; } = default!;
  public Number AsNumber { get; set; } = default!;

  internal static testManyDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDecoder : NullDecoder<ItestFieldObject>
{
  public ICollection<string> Strings { get; set; } = default!;

  internal static testFieldDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParamDecoder : NullDecoder<ItestParamObject>
{
  public ItestMany? AfterId { get; set; } = default!;
  public ItestMany BeforeId { get; set; } = default!;

  internal static testParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_allDecoders
{
  public static IDecoderRepositoryBuilder Addtest_allDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGuid>(testGuidDecoder.Factory)
      .AddDecoder<testOne>(testOneDecoder.Factory)
      .AddDecoder<ItestMany>(testManyDecoder.Factory)
      .AddDecoder<ItestFieldObject>(testFieldDecoder.Factory)
      .AddDecoder<ItestParamObject>(testParamDecoder.Factory);
}
