//HintName: test_descr-double_Model.gen.cs
// Generated from {CurrentDirectory}descr-double.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_double;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrDbl
  : GqlpModelBase
  , ItestDescrDbl
{
  public ItestDescrDblObject? As_DescrDbl { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrDblObject
  : GqlpModelBase
  , ItestDescrDblObject
{

  public testDescrDblObject
    ()
  {
  }
}
