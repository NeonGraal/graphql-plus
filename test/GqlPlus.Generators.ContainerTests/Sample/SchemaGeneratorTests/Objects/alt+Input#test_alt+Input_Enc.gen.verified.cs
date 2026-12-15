//HintName: test_alt+Input_Enc.gen.cs
// Generated from {CurrentDirectory}alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltInpEncoder : IEncoder<ItestAltInpObject>
{
  public IGqlpValue Encode(ItestAltInpObject input)
    => new GqlpUnit();

  internal static testAltInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltInpEncoder : IEncoder<ItestAltAltInpObject>
{
  public IGqlpValue Encode(ItestAltAltInpObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltInpObject>(testAltInpEncoder.Factory)
      .AddEncoder<ItestAltAltInpObject>(testAltAltInpEncoder.Factory);
}
