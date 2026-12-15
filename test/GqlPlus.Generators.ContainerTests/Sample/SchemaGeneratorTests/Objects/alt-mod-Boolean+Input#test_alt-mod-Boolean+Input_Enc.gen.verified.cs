//HintName: test_alt-mod-Boolean+Input_Enc.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModBoolInpEncoder : IEncoder<ItestAltModBoolInpObject>
{
  public IGqlpValue Encode(ItestAltModBoolInpObject input)
    => new GqlpUnit();

  internal static testAltModBoolInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModBoolInpEncoder : IEncoder<ItestAltAltModBoolInpObject>
{
  public IGqlpValue Encode(ItestAltAltModBoolInpObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltModBoolInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_Boolean_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_mod_Boolean_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltModBoolInpObject>(testAltModBoolInpEncoder.Factory)
      .AddEncoder<ItestAltAltModBoolInpObject>(testAltAltModBoolInpEncoder.Factory);
}
