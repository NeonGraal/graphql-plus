//HintName: test_generic-parent-descr+Output_Enc.gen.cs
// Generated from {CurrentDirectory}generic-parent-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcPrntDescrOutpEncoder<TType> : IEncoder<ItestGnrcPrntDescrOutpObject<TType>>
{
  public IGqlpValue Encode(ItestGnrcPrntDescrOutpObject<TType> input)
    => new GqlpUnit();
}
