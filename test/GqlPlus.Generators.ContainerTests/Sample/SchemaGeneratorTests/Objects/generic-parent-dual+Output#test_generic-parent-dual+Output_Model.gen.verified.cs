//HintName: test_generic-parent-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualOutp
  : testRefGnrcPrntDualOutp<ItestAltGnrcPrntDualOutp>
  , ItestGnrcPrntDualOutp
{
  public ItestGnrcPrntDualOutpObject? As_GnrcPrntDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualOutpObject
  : testRefGnrcPrntDualOutpObject<ItestAltGnrcPrntDualOutp>
  , ItestGnrcPrntDualOutpObject
{

  public testGnrcPrntDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntDualOutpObject<TRef>? As_RefGnrcPrntDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualOutpObject<TRef>
{

  public testRefGnrcPrntDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualOutp
  : GqlpModelBase
  , ItestAltGnrcPrntDualOutp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntDualOutpObject? As_AltGnrcPrntDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualOutpObject
  : GqlpModelBase
  , ItestAltGnrcPrntDualOutpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntDualOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
