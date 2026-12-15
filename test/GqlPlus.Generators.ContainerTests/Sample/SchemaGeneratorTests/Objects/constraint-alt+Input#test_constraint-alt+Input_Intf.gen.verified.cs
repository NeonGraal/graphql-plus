//HintName: test_constraint-alt+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltInp<TType>
  : IGqlpInterfaceBase
{
  TType? Astype { get; }
  ItestCnstAltInpObject<TType>? As_CnstAltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltInpObject<TType>
  : IGqlpInterfaceBase
{
}
