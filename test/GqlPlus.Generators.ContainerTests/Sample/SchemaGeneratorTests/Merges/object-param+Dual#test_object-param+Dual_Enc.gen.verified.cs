//HintName: test_object-param+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDualEncoder<TTest,TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDualObject<TTest,TType>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjParamDualObject<TTest,TType> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _type);
}
