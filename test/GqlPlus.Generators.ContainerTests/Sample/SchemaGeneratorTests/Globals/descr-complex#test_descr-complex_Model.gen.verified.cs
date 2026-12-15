//HintName: test_descr-complex_Model.gen.cs
// Generated from {CurrentDirectory}descr-complex.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_complex;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrCmpl
  : GqlpModelBase
  , ItestDescrCmpl
{
  public ItestDescrCmplObject? As_DescrCmpl { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrCmplObject
  : GqlpModelBase
  , ItestDescrCmplObject
{

  public testDescrCmplObject
    ()
  {
  }
}
