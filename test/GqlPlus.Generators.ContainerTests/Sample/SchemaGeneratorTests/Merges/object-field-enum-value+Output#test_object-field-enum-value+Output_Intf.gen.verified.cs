//HintName: test_object-field-enum-value+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-enum-value+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumValueOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueOutpObject? As_ObjFieldEnumValueOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldEnumValueOutpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}
