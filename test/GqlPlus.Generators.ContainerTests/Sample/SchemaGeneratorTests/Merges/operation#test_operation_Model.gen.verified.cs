//HintName: test_operation_Model.gen.cs
// Generated from {CurrentDirectory}operation.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOp
  : GqlpModelBase
  , ItestOp
{
  public ItestOpObject? As_Op { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOpObject
  : GqlpModelBase
  , ItestOpObject
{

  public testOpObject
    ()
  {
  }
}
