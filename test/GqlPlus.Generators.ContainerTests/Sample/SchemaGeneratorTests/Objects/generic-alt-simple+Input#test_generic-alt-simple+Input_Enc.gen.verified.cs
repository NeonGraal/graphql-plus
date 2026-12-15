//HintName: test_generic-alt-simple+Input_Enc.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcAltSmplInpEncoder : IEncoder<ItestGnrcAltSmplInpObject>
{
  public IGqlpValue Encode(ItestGnrcAltSmplInpObject input)
    => new GqlpUnit();

  internal static testGnrcAltSmplInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcAltSmplInpEncoder<TRef> : IEncoder<ItestRefGnrcAltSmplInpObject<TRef>>
{
  public IGqlpValue Encode(ItestRefGnrcAltSmplInpObject<TRef> input)
    => new GqlpUnit();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_simple_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_generic_alt_simple_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestGnrcAltSmplInpObject>(testGnrcAltSmplInpEncoder.Factory);
}
