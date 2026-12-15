//HintName: test_enum-parent-dup_Dec.gen.cs
// Generated from {CurrentDirectory}enum-parent-dup.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent_dup;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntDupDecoder : NullDecoder<testEnumPrntDup>
{
  public string prnt_enumPrntDup { get; set; } = default!;
  public string enumPrntDup { get; set; } = default!;
  public string enumPrntDup { get; set; } = default!;

  internal static testEnumPrntDupDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntDupDecoder : NullDecoder<testPrntEnumPrntDup>
{
  public string prnt_enumPrntDup { get; set; } = default!;
  public string enumPrntDup { get; set; } = default!;

  internal static testPrntEnumPrntDupDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parent_dupDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_parent_dupDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumPrntDup>(testEnumPrntDupDecoder.Factory)
      .AddDecoder<testPrntEnumPrntDup>(testPrntEnumPrntDupDecoder.Factory);
}
