//HintName: test_field-value-descr+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueDescrOutpEncoder : IEncoder<ItestFieldValueDescrOutpObject>
{
  public IGqlpValue Encode(ItestFieldValueDescrOutpObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldValueDescrOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDescrOutpEncoder : IEncoder<testEnumFieldValueDescrOutp>
{
  public IGqlpValue Encode(testEnumFieldValueDescrOutp input)
    => input.EncodeEnum("EnumFieldValueDescrOutp");

  internal static testEnumFieldValueDescrOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_descr_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_value_descr_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldValueDescrOutpObject>(testFieldValueDescrOutpEncoder.Factory)
      .AddEncoder<testEnumFieldValueDescrOutp>(testEnumFieldValueDescrOutpEncoder.Factory);
}
