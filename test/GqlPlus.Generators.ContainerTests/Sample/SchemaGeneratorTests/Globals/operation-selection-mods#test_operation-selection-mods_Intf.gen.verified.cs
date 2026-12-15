//HintName: test_operation-selection-mods_Intf.gen.cs
// Generated from {CurrentDirectory}operation-selection-mods.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection_mods;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctMods
  : IGqlpInterfaceBase
{
  ItestCatOprSlctModsObject? As_CatOprSlctMods { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCatOprSlctModsObject
  : IGqlpInterfaceBase
{
  string First { get; }
  string Last { get; }
  ItestAddrOprSlctMods Address { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctMods
  : IGqlpInterfaceBase
{
  ItestAddrOprSlctModsObject? As_AddrOprSlctMods { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAddrOprSlctModsObject
  : IGqlpInterfaceBase
{
  string Street { get; }
  string City { get; }
  string Country { get; }
}
