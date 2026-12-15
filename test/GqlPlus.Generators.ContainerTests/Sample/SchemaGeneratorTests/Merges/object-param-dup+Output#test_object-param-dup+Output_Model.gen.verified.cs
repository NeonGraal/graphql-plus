//HintName: test_object-param-dup+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamDupOutp<TTest>
  : GqlpModelBase
  , ItestObjParamDupOutp<TTest>
{
  public ItestObjParamDupOutpObject<TTest>? As_ObjParamDupOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjParamDupOutpObject<TTest>
  : GqlpModelBase
  , ItestObjParamDupOutpObject<TTest>
{
  public TTest Test { get; set; }
  public TTest Type { get; set; }

  public testObjParamDupOutpObject
    ( TTest ptest
    , TTest ptype
    )
  {
    Test = ptest;
    Type = ptype;
  }
}
