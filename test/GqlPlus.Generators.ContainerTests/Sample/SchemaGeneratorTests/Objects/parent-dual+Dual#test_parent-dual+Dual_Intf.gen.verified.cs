//HintName: test_parent-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualDual
  : ItestRefPrntDualDual
{
  ItestPrntDualDualObject? As_PrntDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualDualObject
  : ItestRefPrntDualDualObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDualDualObject? As_RefPrntDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualDualObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
