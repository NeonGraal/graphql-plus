//HintName: test_alt-simple+Dual_Model.gen.cs
// Generated from {CurrentDirectory}alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltSmplDual
  : GqlpModelBase
  , ItestAltSmplDual
{
  public string? AsString { get; set; }
  public ItestAltSmplDualObject? As_AltSmplDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltSmplDualObject
  : GqlpModelBase
  , ItestAltSmplDualObject
{

  public testAltSmplDualObject
    ()
  {
  }
}
