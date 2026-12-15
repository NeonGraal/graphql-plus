//HintName: test_constraint-alt+Input_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltInpEncoder<TType> : IEncoder<ItestCnstAltInpObject<TType>>
{
  public IGqlpValue Encode(ItestCnstAltInpObject<TType> input)
    => new GqlpUnit();
}
