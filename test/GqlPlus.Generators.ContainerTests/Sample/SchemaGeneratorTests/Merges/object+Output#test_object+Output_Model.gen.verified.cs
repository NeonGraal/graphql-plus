//HintName: test_object+Output_Model.gen.cs
// Generated from {CurrentDirectory}object+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjOutp
  : GqlpModelBase
  , ItestObjOutp
{
  public ItestObjOutpObject? As_ObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjOutpObject
  : GqlpModelBase
  , ItestObjOutpObject
{

  public testObjOutpObject
    ()
  {
  }
}
