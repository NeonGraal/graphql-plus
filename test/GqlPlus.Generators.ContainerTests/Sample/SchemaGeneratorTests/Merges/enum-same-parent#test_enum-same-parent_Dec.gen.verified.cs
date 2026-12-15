//HintName: test_enum-same-parent_Dec.gen.cs
// Generated from {CurrentDirectory}enum-same-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_same_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumSamePrntDecoder : NullDecoder<testEnumSamePrnt>
{
  public string prnt_enumSamePrnt { get; set; } = default!;
  public string enumSamePrnt { get; set; } = default!;

  internal static testEnumSamePrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumSamePrntDecoder : NullDecoder<testPrntEnumSamePrnt>
{
  public string prnt_enumSamePrnt { get; set; } = default!;

  internal static testPrntEnumSamePrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_same_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_same_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumSamePrnt>(testEnumSamePrntDecoder.Factory)
      .AddDecoder<testPrntEnumSamePrnt>(testPrntEnumSamePrntDecoder.Factory);
}
