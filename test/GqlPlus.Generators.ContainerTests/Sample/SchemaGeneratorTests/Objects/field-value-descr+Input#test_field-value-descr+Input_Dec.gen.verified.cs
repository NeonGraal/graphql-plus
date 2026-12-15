//HintName: test_field-value-descr+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueDescrInpDecoder : NullDecoder<ItestFieldValueDescrInpObject>
{
  public testEnumFieldValueDescrInp Field { get; set; } = default!;

  internal static testFieldValueDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDescrInpDecoder : NullDecoder<testEnumFieldValueDescrInp>
{
  public string fieldValueDescrInp { get; set; } = default!;

  internal static testEnumFieldValueDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_descr_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_descr_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldValueDescrInpObject>(testFieldValueDescrInpDecoder.Factory)
      .AddDecoder<testEnumFieldValueDescrInp>(testEnumFieldValueDescrInpDecoder.Factory);
}
