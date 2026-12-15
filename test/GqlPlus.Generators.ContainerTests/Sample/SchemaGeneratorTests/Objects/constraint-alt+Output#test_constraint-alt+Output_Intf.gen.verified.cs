//HintName: test_constraint-alt+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltOutp<TType>
  : IGqlpInterfaceBase
{
  TType? Astype { get; }
  ItestCnstAltOutpObject<TType>? As_CnstAltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltOutpObject<TType>
  : IGqlpInterfaceBase
{
}
