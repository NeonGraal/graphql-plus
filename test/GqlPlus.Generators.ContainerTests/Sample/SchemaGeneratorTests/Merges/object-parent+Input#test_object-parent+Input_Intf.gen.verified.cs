//HintName: test_object-parent+Input_Intf.gen.cs
// Generated from {CurrentDirectory}object-parent+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjPrntInp
  : ItestRefObjPrntInp
{
  ItestObjPrntInpObject? As_ObjPrntInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjPrntInpObject
  : ItestRefObjPrntInpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefObjPrntInp
  : IGqlpInterfaceBase
{
  ItestRefObjPrntInpObject? As_RefObjPrntInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefObjPrntInpObject
  : IGqlpInterfaceBase
{
}
