//HintName: test_parent-descr+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}parent-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDescrDual
  : ItestRefPrntDescrDual
{
  ItestPrntDescrDualObject? As_PrntDescrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDescrDualObject
  : ItestRefPrntDescrDualObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDescrDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDescrDualObject? As_RefPrntDescrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDescrDualObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
