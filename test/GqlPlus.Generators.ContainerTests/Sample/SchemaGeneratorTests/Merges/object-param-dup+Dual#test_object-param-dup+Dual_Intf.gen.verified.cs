//HintName: test_object-param-dup+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjParamDupDual<TTest>
  : IGqlpInterfaceBase
{
  ItestObjParamDupDualObject<TTest>? As_ObjParamDupDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjParamDupDualObject<TTest>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TTest Type { get; }
}
