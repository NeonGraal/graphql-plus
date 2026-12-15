//HintName: test_generic-parent-dual+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualInp
  : testRefGnrcPrntDualInp<ItestAltGnrcPrntDualInp>
  , ItestGnrcPrntDualInp
{
  public ItestGnrcPrntDualInpObject? As_GnrcPrntDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDualInpObject
  : testRefGnrcPrntDualInpObject<ItestAltGnrcPrntDualInp>
  , ItestGnrcPrntDualInpObject
{

  public testGnrcPrntDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntDualInpObject<TRef>? As_RefGnrcPrntDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntDualInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntDualInpObject<TRef>
{

  public testRefGnrcPrntDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualInp
  : GqlpModelBase
  , ItestAltGnrcPrntDualInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntDualInpObject? As_AltGnrcPrntDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntDualInpObject
  : GqlpModelBase
  , ItestAltGnrcPrntDualInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntDualInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
