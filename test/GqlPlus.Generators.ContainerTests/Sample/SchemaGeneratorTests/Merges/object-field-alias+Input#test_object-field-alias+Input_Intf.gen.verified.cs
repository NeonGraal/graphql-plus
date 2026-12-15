//HintName: test_object-field-alias+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasInp
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasInpObject? As_ObjFieldAliasInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasInpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasInp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasInp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasInpObject? As_FldObjFieldAliasInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasInpObject
  : IGqlpInterfaceBase
{
}
