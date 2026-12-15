//HintName: test_object-field-type-alias+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldTypeAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldTypeAliasOutpObject? As_ObjFieldTypeAliasOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldTypeAliasOutpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
