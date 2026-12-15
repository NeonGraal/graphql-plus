//HintName: test_field-value+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-value+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueInpDecoder : NullDecoder<ItestFieldValueInpObject>
{
  public testEnumFieldValueInp Field { get; set; } = default!;

  internal static testFieldValueInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueInpDecoder : NullDecoder<testEnumFieldValueInp>
{
  public string fieldValueInp { get; set; } = default!;

  internal static testEnumFieldValueInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldValueInpObject>(testFieldValueInpDecoder.Factory)
      .AddDecoder<testEnumFieldValueInp>(testEnumFieldValueInpDecoder.Factory);
}
