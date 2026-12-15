//HintName: test_field-mod-Enum+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModEnumDualEncoder : IEncoder<ItestFieldModEnumDualObject>
{
  public IGqlpValue Encode(ItestFieldModEnumDualObject input)
    => new GqlpUnit();

  internal static testFieldModEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldModEnumDualEncoder : IEncoder<testEnumFieldModEnumDual>
{
  public IGqlpValue Encode(testEnumFieldModEnumDual input)
    => input.EncodeEnum("EnumFieldModEnumDual");

  internal static testEnumFieldModEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_Enum_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_mod_Enum_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldModEnumDualObject>(testFieldModEnumDualEncoder.Factory)
      .AddEncoder<testEnumFieldModEnumDual>(testEnumFieldModEnumDualEncoder.Factory);
}
