//HintName: test_object-parent+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjPrntDual
  : ItestRefObjPrntDual
{
  ItestObjPrntDualObject? As_ObjPrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjPrntDualObject
  : ItestRefObjPrntDualObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefObjPrntDual
  : IGqlpInterfaceBase
{
  ItestRefObjPrntDualObject? As_RefObjPrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefObjPrntDualObject
  : IGqlpInterfaceBase
{
}
