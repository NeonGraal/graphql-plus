//HintName: test_generic-parent-dual-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualPrntOutp
  : testRefGnrcPrntDualPrntOutp<ItestAltGnrcPrntDualPrntOutp>
  , ItestGnrcPrntDualPrntOutp
{
  public ItestGnrcPrntDualPrntOutpObject? As_GnrcPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualPrntOutpObject
  : testRefGnrcPrntDualPrntOutpObject<ItestAltGnrcPrntDualPrntOutp>
  , ItestGnrcPrntDualPrntOutpObject
{

  public testGnrcPrntDualPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualPrntOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualPrntOutp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefGnrcPrntDualPrntOutpObject<TRef>? As_RefGnrcPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualPrntOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualPrntOutpObject<TRef>
{

  public testRefGnrcPrntDualPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualPrntOutp
  : GqlpModelBase
  , ItestAltGnrcPrntDualPrntOutp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntDualPrntOutpObject? As_AltGnrcPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualPrntOutpObject
  : GqlpModelBase
  , ItestAltGnrcPrntDualPrntOutpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntDualPrntOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
