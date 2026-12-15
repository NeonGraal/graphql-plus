//HintName: test_generic-parent-dual-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualPrntInp
  : testRefGnrcPrntDualPrntInp<ItestAltGnrcPrntDualPrntInp>
  , ItestGnrcPrntDualPrntInp
{
  public ItestGnrcPrntDualPrntInpObject? As_GnrcPrntDualPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualPrntInpObject
  : testRefGnrcPrntDualPrntInpObject<ItestAltGnrcPrntDualPrntInp>
  , ItestGnrcPrntDualPrntInpObject
{

  public testGnrcPrntDualPrntInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualPrntInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualPrntInp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefGnrcPrntDualPrntInpObject<TRef>? As_RefGnrcPrntDualPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualPrntInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualPrntInpObject<TRef>
{

  public testRefGnrcPrntDualPrntInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualPrntInp
  : GqlpModelBase
  , ItestAltGnrcPrntDualPrntInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntDualPrntInpObject? As_AltGnrcPrntDualPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualPrntInpObject
  : GqlpModelBase
  , ItestAltGnrcPrntDualPrntInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntDualPrntInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
