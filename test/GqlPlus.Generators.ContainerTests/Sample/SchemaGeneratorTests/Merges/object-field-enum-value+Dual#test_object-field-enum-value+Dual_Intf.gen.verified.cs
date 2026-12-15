//HintName: test_object-field-enum-value+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-enum-value+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_value_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueDual
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueDualObject? As_ObjFieldEnumValueDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueDualObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}
