//HintName: test_constraint-alt+Output_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltOutpEncoder<TType> : IEncoder<ItestCnstAltOutpObject<TType>>
{
  public IGqlpValue Encode(ItestCnstAltOutpObject<TType> input)
    => new GqlpUnit();
}
