//HintName: test_parent-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDualDual
  : testRefPrntDualDual
  , ItestPrntDualDual
{
  public ItestPrntDualDualObject? As_PrntDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDualDualObject
  : testRefPrntDualDualObject
  , ItestPrntDualDualObject
{

  public testPrntDualDualObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDualDual
  : GqlpModelBase
  , ItestRefPrntDualDual
{
  public string? AsString { get; set; }
  public ItestRefPrntDualDualObject? As_RefPrntDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDualDualObject
  : GqlpModelBase
  , ItestRefPrntDualDualObject
{
  public decimal Parent { get; set; }

  public testRefPrntDualDualObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
