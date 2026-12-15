//HintName: test_field-value+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field-value+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueOutpEncoder : IEncoder<ItestFieldValueOutpObject>
{
  public IGqlpValue Encode(ItestFieldValueOutpObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldValueOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueOutpEncoder : IEncoder<testEnumFieldValueOutp>
{
  public IGqlpValue Encode(testEnumFieldValueOutp input)
    => input.EncodeEnum("EnumFieldValueOutp");

  internal static testEnumFieldValueOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_value_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldValueOutpObject>(testFieldValueOutpEncoder.Factory)
      .AddEncoder<testEnumFieldValueOutp>(testEnumFieldValueOutpEncoder.Factory);
}
