//HintName: test_parent-alt+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltDual
  : testRefPrntAltDual
  , ItestPrntAltDual
{
  public decimal? AsNumber { get; set; }
  public ItestPrntAltDualObject? As_PrntAltDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltDualObject
  : testRefPrntAltDualObject
  , ItestPrntAltDualObject
{

  public testPrntAltDualObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltDual
  : GqlpModelBase
  , ItestRefPrntAltDual
{
  public string? AsString { get; set; }
  public ItestRefPrntAltDualObject? As_RefPrntAltDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltDualObject
  : GqlpModelBase
  , ItestRefPrntAltDualObject
{
  public decimal Parent { get; set; }

  public testRefPrntAltDualObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
