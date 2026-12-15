//HintName: test_object-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntDual
  : testRefObjPrntDual
  , ItestObjPrntDual
{
  public ItestObjPrntDualObject? As_ObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjPrntDualObject
  : testRefObjPrntDualObject
  , ItestObjPrntDualObject
{

  public testObjPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntDual
  : GqlpModelBase
  , ItestRefObjPrntDual
{
  public ItestRefObjPrntDualObject? As_RefObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefObjPrntDualObject
  : GqlpModelBase
  , ItestRefObjPrntDualObject
{

  public testRefObjPrntDualObject
    ()
  {
  }
}
