//HintName: test_generic-parent-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualDual
  : testRefGnrcPrntDualDual<ItestAltGnrcPrntDualDual>
  , ItestGnrcPrntDualDual
{
  public ItestGnrcPrntDualDualObject? As_GnrcPrntDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualDualObject
  : testRefGnrcPrntDualDualObject<ItestAltGnrcPrntDualDual>
  , ItestGnrcPrntDualDualObject
{

  public testGnrcPrntDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntDualDualObject<TRef>? As_RefGnrcPrntDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualDualObject<TRef>
{

  public testRefGnrcPrntDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualDual
  : GqlpModelBase
  , ItestAltGnrcPrntDualDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntDualDualObject? As_AltGnrcPrntDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualDualObject
  : GqlpModelBase
  , ItestAltGnrcPrntDualDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntDualDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
