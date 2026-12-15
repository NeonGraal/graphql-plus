//HintName: test_object-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntInp
  : testRefObjPrntInp
  , ItestObjPrntInp
{
  public ItestObjPrntInpObject? As_ObjPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntInpObject
  : testRefObjPrntInpObject
  , ItestObjPrntInpObject
{

  public testObjPrntInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntInp
  : GqlpModelBase
  , ItestRefObjPrntInp
{
  public ItestRefObjPrntInpObject? As_RefObjPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntInpObject
  : GqlpModelBase
  , ItestRefObjPrntInpObject
{

  public testRefObjPrntInpObject
    ()
  {
  }
}
