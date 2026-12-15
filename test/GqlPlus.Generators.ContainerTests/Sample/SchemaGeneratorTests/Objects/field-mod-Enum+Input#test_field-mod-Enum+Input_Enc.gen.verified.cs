//HintName: test_field-mod-Enum+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModEnumInpEncoder : IEncoder<ItestFieldModEnumInpObject>
{
  public IGqlpValue Encode(ItestFieldModEnumInpObject input)
    => new GqlpUnit();

  internal static testFieldModEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldModEnumInpEncoder : IEncoder<testEnumFieldModEnumInp>
{
  public IGqlpValue Encode(testEnumFieldModEnumInp input)
    => input.EncodeEnum("EnumFieldModEnumInp");

  internal static testEnumFieldModEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_Enum_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_mod_Enum_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldModEnumInpObject>(testFieldModEnumInpEncoder.Factory)
      .AddEncoder<testEnumFieldModEnumInp>(testEnumFieldModEnumInpEncoder.Factory);
}
