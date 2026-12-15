//HintName: test_object-field+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-field+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldInp
  : IGqlpInterfaceBase
{
  ItestObjFieldInpObject? As_ObjFieldInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldInpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldInp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldInp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldInpObject? As_FldObjFieldInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldInpObject
  : IGqlpInterfaceBase
{
}
