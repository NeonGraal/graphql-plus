//HintName: test_parent-alt+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}parent-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntAltDual
  : ItestRefPrntAltDual
{
  decimal? AsNumber { get; }
  ItestPrntAltDualObject? As_PrntAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntAltDualObject
  : ItestRefPrntAltDualObject
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntAltDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntAltDualObject? As_RefPrntAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntAltDualObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
