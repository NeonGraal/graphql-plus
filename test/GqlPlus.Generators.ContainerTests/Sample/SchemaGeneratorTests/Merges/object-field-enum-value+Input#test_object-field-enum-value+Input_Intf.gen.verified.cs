//HintName: test_object-field-enum-value+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-enum-value+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumValueInp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueInpObject? As_ObjFieldEnumValueInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumValueInpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}
