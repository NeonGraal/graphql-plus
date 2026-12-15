//HintName: test_object-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntOutp
  : testRefObjPrntOutp
  , ItestObjPrntOutp
{
  public ItestObjPrntOutpObject? As_ObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntOutpObject
  : testRefObjPrntOutpObject
  , ItestObjPrntOutpObject
{

  public testObjPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntOutp
  : GqlpModelBase
  , ItestRefObjPrntOutp
{
  public ItestRefObjPrntOutpObject? As_RefObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntOutpObject
  : GqlpModelBase
  , ItestRefObjPrntOutpObject
{

  public testRefObjPrntOutpObject
    ()
  {
  }
}
