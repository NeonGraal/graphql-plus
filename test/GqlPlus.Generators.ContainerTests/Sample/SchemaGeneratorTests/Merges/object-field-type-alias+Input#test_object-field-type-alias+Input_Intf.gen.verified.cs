//HintName: test_object-field-type-alias+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldTypeAliasInp
  : IGqlpInterfaceBase
{
  ItestObjFieldTypeAliasInpObject? As_ObjFieldTypeAliasInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldTypeAliasInpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
