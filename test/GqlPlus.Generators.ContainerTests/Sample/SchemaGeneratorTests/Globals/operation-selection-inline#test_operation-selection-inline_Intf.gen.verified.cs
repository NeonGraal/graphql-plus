//HintName: test_operation-selection-inline_Intf.gen.cs
// Generated from {CurrentDirectory}operation-selection-inline.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection_inline;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctInln
  : IGqlpInterfaceBase
{
  ItestCatOprSlctInlnObject? As_CatOprSlctInln { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctInlnObject
  : IGqlpInterfaceBase
{
  string First { get; }
  string Last { get; }
  ItestAddrOprSlctInln Address { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctInln
  : IGqlpInterfaceBase
{
  ItestFullOprSlctInln? AsFullOprSlctInln { get; }
  string? AsString { get; }
  ItestAddrOprSlctInlnObject? As_AddrOprSlctInln { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctInlnObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFullOprSlctInln
  : IGqlpInterfaceBase
{
  ItestFullOprSlctInlnObject? As_FullOprSlctInln { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFullOprSlctInlnObject
  : IGqlpInterfaceBase
{
  string Street { get; }
  string City { get; }
  string Country { get; }
}
