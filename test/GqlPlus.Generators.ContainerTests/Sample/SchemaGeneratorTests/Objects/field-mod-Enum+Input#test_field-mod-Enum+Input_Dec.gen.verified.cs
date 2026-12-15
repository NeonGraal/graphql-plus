//HintName: test_field-mod-Enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModEnumInpDecoder : NullDecoder<ItestFieldModEnumInpObject>
{
  public IDictionary<testEnumFieldModEnumInp, string> Field { get; set; } = default!;

  internal static testFieldModEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldModEnumInpDecoder : NullDecoder<testEnumFieldModEnumInp>
{
  public string value { get; set; } = default!;

  internal static testEnumFieldModEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_Enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_mod_Enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldModEnumInpObject>(testFieldModEnumInpDecoder.Factory)
      .AddDecoder<testEnumFieldModEnumInp>(testEnumFieldModEnumInpDecoder.Factory);
}
