//HintName: test_parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDual
  : testRefPrntDual
  , ItestPrntDual
{
  public ItestPrntDualObject? As_PrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDualObject
  : testRefPrntDualObject
  , ItestPrntDualObject
{

  public testPrntDualObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDual
  : GqlpModelBase
  , ItestRefPrntDual
{
  public string? AsString { get; set; }
  public ItestRefPrntDualObject? As_RefPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDualObject
  : GqlpModelBase
  , ItestRefPrntDualObject
{
  public decimal Parent { get; set; }

  public testRefPrntDualObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
