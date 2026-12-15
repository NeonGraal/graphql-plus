//HintName: test_operation-selection-spread_Intf.gen.cs
// Generated from {CurrentDirectory}operation-selection-spread.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection_spread;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctSprd
  : IGqlpInterfaceBase
{
  ItestCatOprSlctSprdObject? As_CatOprSlctSprd { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctSprdObject
  : IGqlpInterfaceBase
{
  string First { get; }
  string Last { get; }
  ItestAddrOprSlctSprd Address { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctSprd
  : IGqlpInterfaceBase
{
  ItestAddrOprSlctSprdObject? As_AddrOprSlctSprd { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctSprdObject
  : IGqlpInterfaceBase
{
  string Street { get; }
  string City { get; }
  string Country { get; }
}
