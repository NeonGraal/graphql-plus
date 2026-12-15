//HintName: test_parent-param-diff+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent-param-diff+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_diff_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntParamDiffInpEncoder<TA>(
  IEncoderRepository encoders
) : IEncoder<ItestPrntParamDiffInpObject<TA>>
{
  private readonly Encoder<ItestRefPrntParamDiffInpObject<TA>> _itestRefPrntParamDiffInp = encoders.EncoderFor<ItestRefPrntParamDiffInpObject<TA>>();
  private readonly Encoder<TA> _a = encoders.EncoderFor<TA>();
  public IGqlpValue Encode(ItestPrntParamDiffInpObject<TA> input)
    => _itestRefPrntParamDiffInp.Encode(input)
      .AddEncoded("field", input.Field, _a);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntParamDiffInpEncoder<TB> : IEncoder<ItestRefPrntParamDiffInpObject<TB>>
{
  public IGqlpValue Encode(ItestRefPrntParamDiffInpObject<TB> input)
    => new GqlpUnit();
}
