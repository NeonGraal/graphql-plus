//HintName: test_field-enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumInpDecoder : NullDecoder<ItestFieldEnumInpObject>
{
  public testEnumFieldEnumInp Field { get; set; } = default!;

  internal static testFieldEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumInpDecoder : NullDecoder<testEnumFieldEnumInp>
{
  public string fieldEnumInp { get; set; } = default!;

  internal static testEnumFieldEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldEnumInpObject>(testFieldEnumInpDecoder.Factory)
      .AddDecoder<testEnumFieldEnumInp>(testEnumFieldEnumInpDecoder.Factory);
}
