//HintName: test_object-field-alias+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasOutpObject? As_ObjFieldAliasOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldAliasOutpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasOutp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasOutpObject? As_FldObjFieldAliasOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldAliasOutpObject
  : IGqlpInterfaceBase
{
}
