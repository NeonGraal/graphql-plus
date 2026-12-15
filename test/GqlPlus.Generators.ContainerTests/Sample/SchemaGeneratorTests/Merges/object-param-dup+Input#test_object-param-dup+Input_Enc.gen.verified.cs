//HintName: test_object-param-dup+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDupInpEncoder<TTest>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDupInpObject<TTest>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  public IGqlpValue Encode(ItestObjParamDupInpObject<TTest> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _test);
}
