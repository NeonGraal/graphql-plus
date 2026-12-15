//HintName: test_alt-simple+Input_Enc.gen.cs
// Generated from {CurrentDirectory}alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltSmplInpEncoder : IEncoder<ItestAltSmplInpObject>
{
  public IGqlpValue Encode(ItestAltSmplInpObject input)
    => new GqlpUnit();

  internal static testAltSmplInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_simple_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_simple_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltSmplInpObject>(testAltSmplInpEncoder.Factory);
}
