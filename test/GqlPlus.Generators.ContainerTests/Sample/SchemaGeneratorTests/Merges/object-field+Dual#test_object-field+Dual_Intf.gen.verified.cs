//HintName: test_object-field+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-field+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldDual
  : IGqlpInterfaceBase
{
  ItestObjFieldDualObject? As_ObjFieldDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldDualObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldDual
  : IGqlpInterfaceBase
{
  ItestFldObjFieldDualObject? As_FldObjFieldDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldDualObject
  : IGqlpInterfaceBase
{
}
