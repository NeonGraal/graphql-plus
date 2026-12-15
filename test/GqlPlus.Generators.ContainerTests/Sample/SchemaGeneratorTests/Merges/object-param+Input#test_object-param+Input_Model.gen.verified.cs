//HintName: test_object-param+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamInp<TTest,TType>
  : GqlpModelBase
  , ItestObjParamInp<TTest,TType>
{
  public ItestObjParamInpObject<TTest,TType>? As_ObjParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamInpObject<TTest,TType>
  : GqlpModelBase
  , ItestObjParamInpObject<TTest,TType>
{
  public TTest Test { get; set; }
  public TType Type { get; set; }

  public testObjParamInpObject
    ( TTest ptest
    , TType ptype
    )
  {
    Test = ptest;
    Type = ptype;
  }
}
