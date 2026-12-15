//HintName: test_object-alias+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAliasDual
  : IGqlpInterfaceBase
{
  ItestObjAliasDualObject? As_ObjAliasDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAliasDualObject
  : IGqlpInterfaceBase
{
}
