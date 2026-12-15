//HintName: test_alt-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}alt-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltDescrDual
  : GqlpModelBase
  , ItestAltDescrDual
{
  public string? AsString { get; set; }
  public ItestAltDescrDualObject? As_AltDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltDescrDualObject
  : GqlpModelBase
  , ItestAltDescrDualObject
{

  public testAltDescrDualObject
    ()
  {
  }
}
