//HintName: test_generic-parent-descr+Input_Enc.gen.cs
// Generated from {CurrentDirectory}generic-parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_descr_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testGnrcPrntDescrInpEncoder<TType> : IEncoder<ItestGnrcPrntDescrInpObject<TType>>
{
  public IGqlpValue Encode(ItestGnrcPrntDescrInpObject<TType> input)
    => new GqlpUnit();
}
