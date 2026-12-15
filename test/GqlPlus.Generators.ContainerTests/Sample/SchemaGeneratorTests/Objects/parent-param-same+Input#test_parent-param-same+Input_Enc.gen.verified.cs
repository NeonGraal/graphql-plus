//HintName: test_parent-param-same+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent-param-same+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_same_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntParamSameInpEncoder<TA>(
  IEncoderRepository encoders
) : IEncoder<ItestPrntParamSameInpObject<TA>>
{
  private readonly Encoder<ItestRefPrntParamSameInpObject<TA>> _itestRefPrntParamSameInp = encoders.EncoderFor<ItestRefPrntParamSameInpObject<TA>>();
  private readonly Encoder<TA> _a = encoders.EncoderFor<TA>();
  public IGqlpValue Encode(ItestPrntParamSameInpObject<TA> input)
    => _itestRefPrntParamSameInp.Encode(input)
      .AddEncoded("field", input.Field, _a);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntParamSameInpEncoder<TA> : IEncoder<ItestRefPrntParamSameInpObject<TA>>
{
  public IGqlpValue Encode(ItestRefPrntParamSameInpObject<TA> input)
    => new GqlpUnit();
}
