//HintName: test_object-param-dup+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjParamDupInp<TTest>
  : GqlpModelBase
  , ItestObjParamDupInp<TTest>
{
  public ItestObjParamDupInpObject<TTest>? As_ObjParamDupInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjParamDupInpObject<TTest>
  : GqlpModelBase
  , ItestObjParamDupInpObject<TTest>
{
  public TTest Test { get; set; }
  public TTest Type { get; set; }

  public testObjParamDupInpObject
    ( TTest ptest
    , TTest ptype
    )
  {
    Test = ptest;
    Type = ptype;
  }
}
