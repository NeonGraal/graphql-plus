//HintName: test_object-alias+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAliasDual
  : GqlpModelBase
  , ItestObjAliasDual
{
  public ItestObjAliasDualObject? As_ObjAliasDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAliasDualObject
  : GqlpModelBase
  , ItestObjAliasDualObject
{

  public testObjAliasDualObject
    ()
  {
  }
}
