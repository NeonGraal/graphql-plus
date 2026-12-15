//HintName: test_parent+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}parent+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDual
  : ItestRefPrntDual
{
  ItestPrntDualObject? As_PrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualObject
  : ItestRefPrntDualObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDualObject? As_RefPrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
