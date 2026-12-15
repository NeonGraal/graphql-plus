//HintName: test_object-field-enum-alias+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-enum-alias+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumAliasOutpObject? As_ObjFieldEnumAliasOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumAliasOutpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}
