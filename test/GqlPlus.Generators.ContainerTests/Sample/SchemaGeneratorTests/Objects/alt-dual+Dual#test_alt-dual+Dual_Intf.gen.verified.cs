//HintName: test_alt-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDualDual
  : IGqlpInterfaceBase
{
  ItestObjDualAltDualDual? AsObjDualAltDualDual { get; }
  ItestAltDualDualObject? As_AltDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDualDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjDualAltDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestObjDualAltDualDualObject? As_ObjDualAltDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjDualAltDualDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
