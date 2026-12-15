//HintName: test_object-field-alias+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasDual
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasDualObject? As_ObjFieldAliasDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasDualObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasDual
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasDualObject? As_FldObjFieldAliasDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasDualObject
  : IGqlpInterfaceBase
{
}
