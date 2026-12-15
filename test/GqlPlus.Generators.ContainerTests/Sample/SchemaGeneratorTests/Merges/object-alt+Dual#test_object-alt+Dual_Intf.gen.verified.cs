//HintName: test_object-alt+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDual
  : IGqlpInterfaceBase
{
  ItestObjAltDualType? AsObjAltDualType { get; }
  ItestObjAltDualObject? As_ObjAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualType
  : IGqlpInterfaceBase
{
  ItestObjAltDualTypeObject? As_ObjAltDualType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualTypeObject
  : IGqlpInterfaceBase
{
}
