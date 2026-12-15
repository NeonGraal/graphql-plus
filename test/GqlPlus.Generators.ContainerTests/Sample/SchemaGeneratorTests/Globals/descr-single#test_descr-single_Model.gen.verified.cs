//HintName: test_descr-single_Model.gen.cs
// Generated from {CurrentDirectory}descr-single.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_single;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrSngl
  : GqlpModelBase
  , ItestDescrSngl
{
  public ItestDescrSnglObject? As_DescrSngl { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrSnglObject
  : GqlpModelBase
  , ItestDescrSnglObject
{

  public testDescrSnglObject
    ()
  {
  }
}
