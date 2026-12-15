//HintName: test_object-param+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-param+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDual<TTest,TType>
  : IGqlpInterfaceBase
{
  ItestObjParamDualObject<TTest,TType>? As_ObjParamDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDualObject<TTest,TType>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TType Type { get; }
}
