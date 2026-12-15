//HintName: test_alt-enum+Input_Enc.gen.cs
// Generated from {CurrentDirectory}alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltEnumInpEncoder : IEncoder<ItestAltEnumInpObject>
{
  public IGqlpValue Encode(ItestAltEnumInpObject input)
    => new GqlpUnit();

  internal static testAltEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAltEnumInpEncoder : IEncoder<testEnumAltEnumInp>
{
  public IGqlpValue Encode(testEnumAltEnumInp input)
    => input.EncodeEnum("EnumAltEnumInp");

  internal static testEnumAltEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_enum_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_enum_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltEnumInpObject>(testAltEnumInpEncoder.Factory)
      .AddEncoder<testEnumAltEnumInp>(testEnumAltEnumInpEncoder.Factory);
}
