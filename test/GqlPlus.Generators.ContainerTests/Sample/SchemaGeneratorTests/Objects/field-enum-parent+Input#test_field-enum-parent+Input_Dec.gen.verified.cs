//HintName: test_field-enum-parent+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumPrntInpDecoder : NullDecoder<ItestFieldEnumPrntInpObject>
{
  public testEnumFieldEnumPrntInp Field { get; set; } = default!;

  internal static testFieldEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumPrntInpDecoder : NullDecoder<testEnumFieldEnumPrntInp>
{
  public string prnt_fieldEnumPrntInp { get; set; } = default!;
  public string fieldEnumPrntInp { get; set; } = default!;

  internal static testEnumFieldEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntFieldEnumPrntInpDecoder : NullDecoder<testPrntFieldEnumPrntInp>
{
  public string prnt_fieldEnumPrntInp { get; set; } = default!;

  internal static testPrntFieldEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_parent_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_enum_parent_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldEnumPrntInpObject>(testFieldEnumPrntInpDecoder.Factory)
      .AddDecoder<testEnumFieldEnumPrntInp>(testEnumFieldEnumPrntInpDecoder.Factory)
      .AddDecoder<testPrntFieldEnumPrntInp>(testPrntFieldEnumPrntInpDecoder.Factory);
}
