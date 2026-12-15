//HintName: test_object-alt+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-alt+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInp
  : IGqlpInterfaceBase
{
  ItestObjAltInpType? AsObjAltInpType { get; }
  ItestObjAltInpObject? As_ObjAltInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpType
  : IGqlpInterfaceBase
{
  ItestObjAltInpTypeObject? As_ObjAltInpType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpTypeObject
  : IGqlpInterfaceBase
{
}
