//HintName: test_object-alt+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltDual
  : IGqlpInterfaceBase
{
  ItestObjAltDualType? AsObjAltDualType { get; }
  ItestObjAltDualObject? As_ObjAltDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltDualType
  : IGqlpInterfaceBase
{
  ItestObjAltDualTypeObject? As_ObjAltDualType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltDualTypeObject
  : IGqlpInterfaceBase
{
}
