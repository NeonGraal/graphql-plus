//HintName: test_descr-between_Model.gen.cs
// Generated from {CurrentDirectory}descr-between.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_between;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrBtwn
  : GqlpModelBase
  , ItestDescrBtwn
{
  public ItestDescrBtwnObject? As_DescrBtwn { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrBtwnObject
  : GqlpModelBase
  , ItestDescrBtwnObject
{

  public testDescrBtwnObject
    ()
  {
  }
}
