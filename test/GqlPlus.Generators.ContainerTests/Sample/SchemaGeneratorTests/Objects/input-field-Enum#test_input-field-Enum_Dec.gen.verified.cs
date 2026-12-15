//HintName: test_input-field-Enum_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-Enum.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldEnumDecoder : NullDecoder<ItestInpFieldEnumObject>
{
  public testEnumInpFieldEnum Field { get; set; } = default!;

  internal static testInpFieldEnumDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumInpFieldEnumDecoder : NullDecoder<testEnumInpFieldEnum>
{
  public string inpFieldEnum { get; set; } = default!;

  internal static testEnumInpFieldEnumDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_EnumDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_EnumDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldEnumObject>(testInpFieldEnumDecoder.Factory)
      .AddDecoder<testEnumInpFieldEnum>(testEnumInpFieldEnumDecoder.Factory);
}
