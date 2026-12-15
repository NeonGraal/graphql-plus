//HintName: test_parent-dual+Input_Intf.gen.cs
// Generated from {CurrentDirectory}parent-dual+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualInp
  : ItestRefPrntDualInp
{
  ItestPrntDualInpObject? As_PrntDualInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualInpObject
  : ItestRefPrntDualInpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDualInpObject? As_RefPrntDualInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualInpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
