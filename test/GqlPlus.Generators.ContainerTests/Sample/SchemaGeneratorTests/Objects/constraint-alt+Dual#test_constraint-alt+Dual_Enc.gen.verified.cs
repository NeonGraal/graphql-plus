//HintName: test_constraint-alt+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltDualEncoder<TType> : IEncoder<ItestCnstAltDualObject<TType>>
{
  public IGqlpValue Encode(ItestCnstAltDualObject<TType> input)
    => new GqlpUnit();
}
