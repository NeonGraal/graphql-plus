//HintName: test_object+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjDual
  : GqlpModelBase
  , ItestObjDual
{
  public ItestObjDualObject? As_ObjDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjDualObject
  : GqlpModelBase
  , ItestObjDualObject
{

  public testObjDualObject
    ()
  {
  }
}
