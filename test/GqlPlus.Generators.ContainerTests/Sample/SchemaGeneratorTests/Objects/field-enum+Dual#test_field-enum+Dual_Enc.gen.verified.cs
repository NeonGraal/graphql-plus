//HintName: test_field-enum+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumDualEncoder : IEncoder<ItestFieldEnumDualObject>
{
  public IGqlpValue Encode(ItestFieldEnumDualObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumDualEncoder : IEncoder<testEnumFieldEnumDual>
{
  public IGqlpValue Encode(testEnumFieldEnumDual input)
    => input.EncodeEnum("EnumFieldEnumDual");

  internal static testEnumFieldEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_enum_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldEnumDualObject>(testFieldEnumDualEncoder.Factory)
      .AddEncoder<testEnumFieldEnumDual>(testEnumFieldEnumDualEncoder.Factory);
}
