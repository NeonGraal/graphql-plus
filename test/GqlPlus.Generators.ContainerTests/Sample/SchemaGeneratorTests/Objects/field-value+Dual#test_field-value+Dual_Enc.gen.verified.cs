//HintName: test_field-value+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-value+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueDualEncoder : IEncoder<ItestFieldValueDualObject>
{
  public IGqlpValue Encode(ItestFieldValueDualObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldValueDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDualEncoder : IEncoder<testEnumFieldValueDual>
{
  public IGqlpValue Encode(testEnumFieldValueDual input)
    => input.EncodeEnum("EnumFieldValueDual");

  internal static testEnumFieldValueDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_value_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldValueDualObject>(testFieldValueDualEncoder.Factory)
      .AddEncoder<testEnumFieldValueDual>(testEnumFieldValueDualEncoder.Factory);
}
