//HintName: test_object-param-dup+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjParamDupDual<TTest>
  : GqlpModelBase
  , ItestObjParamDupDual<TTest>
{
  public ItestObjParamDupDualObject<TTest>? As_ObjParamDupDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjParamDupDualObject<TTest>
  : GqlpModelBase
  , ItestObjParamDupDualObject<TTest>
{
  public TTest Test { get; set; }
  public TTest Type { get; set; }

  public testObjParamDupDualObject
    ( TTest ptest
    , TTest ptype
    )
  {
    Test = ptest;
    Type = ptype;
  }
}
