//HintName: test_field-enum+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumInpEncoder : IEncoder<ItestFieldEnumInpObject>
{
  public IGqlpValue Encode(ItestFieldEnumInpObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumInpEncoder : IEncoder<testEnumFieldEnumInp>
{
  public IGqlpValue Encode(testEnumFieldEnumInp input)
    => input.EncodeEnum("EnumFieldEnumInp");

  internal static testEnumFieldEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_enum_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldEnumInpObject>(testFieldEnumInpEncoder.Factory)
      .AddEncoder<testEnumFieldEnumInp>(testEnumFieldEnumInpEncoder.Factory);
}
