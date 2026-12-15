//HintName: test_alt-dual+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDualInp
  : IGqlpInterfaceBase
{
  ItestObjDualAltDualInp? AsObjDualAltDualInp { get; }
  ItestAltDualInpObject? As_AltDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDualInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDualAltDualInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestObjDualAltDualInpObject? As_ObjDualAltDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDualAltDualInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
