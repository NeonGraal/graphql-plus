//HintName: test_object+Input_Model.gen.cs
// Generated from {CurrentDirectory}object+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjInp
  : GqlpModelBase
  , ItestObjInp
{
  public ItestObjInpObject? As_ObjInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjInpObject
  : GqlpModelBase
  , ItestObjInpObject
{

  public testObjInpObject
    ()
  {
  }
}
