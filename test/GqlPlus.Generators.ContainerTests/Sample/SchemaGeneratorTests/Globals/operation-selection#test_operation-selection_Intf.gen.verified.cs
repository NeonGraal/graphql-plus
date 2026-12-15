//HintName: test_operation-selection_Intf.gen.cs
// Generated from {CurrentDirectory}operation-selection.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlct
  : IGqlpInterfaceBase
{
  ItestCatOprSlctObject? As_CatOprSlct { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctObject
  : IGqlpInterfaceBase
{
  string First { get; }
  string Last { get; }
  ItestAddrOprSlct Address { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlct
  : IGqlpInterfaceBase
{
  ItestAddrOprSlctObject? As_AddrOprSlct { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctObject
  : IGqlpInterfaceBase
{
  string Street { get; }
  string City { get; }
  string Country { get; }
}
