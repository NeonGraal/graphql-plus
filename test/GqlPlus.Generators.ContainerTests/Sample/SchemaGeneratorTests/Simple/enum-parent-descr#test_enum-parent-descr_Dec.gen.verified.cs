//HintName: test_enum-parent-descr_Dec.gen.cs
// Generated from {CurrentDirectory}enum-parent-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntDescrDecoder : NullDecoder<testEnumPrntDescr>
{
  public string prnt_enumPrntDescr { get; set; } = default!;
  public string enumPrntDescr { get; set; } = default!;

  internal static testEnumPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntDescrDecoder : NullDecoder<testPrntEnumPrntDescr>
{
  public string prnt_enumPrntDescr { get; set; } = default!;

  internal static testPrntEnumPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parent_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_parent_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumPrntDescr>(testEnumPrntDescrDecoder.Factory)
      .AddDecoder<testPrntEnumPrntDescr>(testPrntEnumPrntDescrDecoder.Factory);
}
