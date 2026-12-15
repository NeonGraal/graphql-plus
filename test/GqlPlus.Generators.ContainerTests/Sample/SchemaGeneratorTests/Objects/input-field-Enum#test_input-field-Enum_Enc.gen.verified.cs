//HintName: test_input-field-Enum_Enc.gen.cs
// Generated from {CurrentDirectory}input-field-Enum.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldEnumEncoder : IEncoder<ItestInpFieldEnumObject>
{
  public IGqlpValue Encode(ItestInpFieldEnumObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testInpFieldEnumEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumInpFieldEnumEncoder : IEncoder<testEnumInpFieldEnum>
{
  public IGqlpValue Encode(testEnumInpFieldEnum input)
    => input.EncodeEnum("EnumInpFieldEnum");

  internal static testEnumInpFieldEnumEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_EnumEncoders
{
  public static IEncoderRepositoryBuilder Addtest_input_field_EnumEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInpFieldEnumObject>(testInpFieldEnumEncoder.Factory)
      .AddEncoder<testEnumInpFieldEnum>(testEnumInpFieldEnumEncoder.Factory);
}
