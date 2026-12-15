//HintName: test_object-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamDual<TTest,TType>
  : GqlpModelBase
  , ItestObjParamDual<TTest,TType>
{
  public ItestObjParamDualObject<TTest,TType>? As_ObjParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamDualObject<TTest,TType>
  : GqlpModelBase
  , ItestObjParamDualObject<TTest,TType>
{
  public TTest Test { get; set; }
  public TType Type { get; set; }

  public testObjParamDualObject
    ( TTest ptest
    , TType ptype
    )
  {
    Test = ptest;
    Type = ptype;
  }
}
