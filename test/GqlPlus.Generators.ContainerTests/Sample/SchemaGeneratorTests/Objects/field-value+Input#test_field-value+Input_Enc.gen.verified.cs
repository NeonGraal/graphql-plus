//HintName: test_field-value+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-value+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueInpEncoder : IEncoder<ItestFieldValueInpObject>
{
  public IGqlpValue Encode(ItestFieldValueInpObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldValueInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueInpEncoder : IEncoder<testEnumFieldValueInp>
{
  public IGqlpValue Encode(testEnumFieldValueInp input)
    => input.EncodeEnum("EnumFieldValueInp");

  internal static testEnumFieldValueInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_value_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldValueInpObject>(testFieldValueInpEncoder.Factory)
      .AddEncoder<testEnumFieldValueInp>(testEnumFieldValueInpEncoder.Factory);
}
