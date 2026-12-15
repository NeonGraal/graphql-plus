//HintName: test_constraint-alt+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltDual<TType>
  : IGqlpInterfaceBase
{
  TType? Astype { get; }
  ItestCnstAltDualObject<TType>? As_CnstAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltDualObject<TType>
  : IGqlpInterfaceBase
{
}
