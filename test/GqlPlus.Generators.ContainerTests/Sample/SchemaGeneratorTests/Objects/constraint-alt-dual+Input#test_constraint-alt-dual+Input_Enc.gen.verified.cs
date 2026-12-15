//HintName: test_constraint-alt-dual+Input_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltDualInpEncoder : IEncoder<ItestCnstAltDualInpObject>
{
  public IGqlpValue Encode(ItestCnstAltDualInpObject input)
    => new GqlpUnit();

  internal static testCnstAltDualInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstAltDualInpEncoder<TRef> : IEncoder<ItestRefCnstAltDualInpObject<TRef>>
{
  public IGqlpValue Encode(ItestRefCnstAltDualInpObject<TRef> input)
    => new GqlpUnit();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstAltDualInpEncoder : IEncoder<ItestPrntCnstAltDualInpObject>
{
  public IGqlpValue Encode(ItestPrntCnstAltDualInpObject input)
    => new GqlpUnit();

  internal static testPrntCnstAltDualInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstAltDualInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestAltCnstAltDualInpObject>
{
  private readonly Encoder<ItestPrntCnstAltDualInpObject> _itestPrntCnstAltDualInp = encoders.EncoderFor<ItestPrntCnstAltDualInpObject>();
  public IGqlpValue Encode(ItestAltCnstAltDualInpObject input)
    => _itestPrntCnstAltDualInp.Encode(input)
      .Add("alt", input.Alt.Encode());

  internal static testAltCnstAltDualInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_alt_dual_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_constraint_alt_dual_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCnstAltDualInpObject>(testCnstAltDualInpEncoder.Factory)
      .AddEncoder<ItestPrntCnstAltDualInpObject>(testPrntCnstAltDualInpEncoder.Factory)
      .AddEncoder<ItestAltCnstAltDualInpObject>(testAltCnstAltDualInpEncoder.Factory);
}
