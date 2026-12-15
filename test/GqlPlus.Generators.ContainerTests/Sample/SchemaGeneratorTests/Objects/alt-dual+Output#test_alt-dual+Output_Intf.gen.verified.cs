//HintName: test_alt-dual+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDualOutp
  : IGqlpInterfaceBase
{
  ItestObjDualAltDualOutp? AsObjDualAltDualOutp { get; }
  ItestAltDualOutpObject? As_AltDualOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDualOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDualAltDualOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestObjDualAltDualOutpObject? As_ObjDualAltDualOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDualAltDualOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
