//HintName: test_generic-parent-param+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntParamInp
  : testRefGnrcPrntParamInp<ItestAltGnrcPrntParamInp>
  , ItestGnrcPrntParamInp
{
  public ItestGnrcPrntParamInpObject? As_GnrcPrntParamInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntParamInpObject
  : testRefGnrcPrntParamInpObject<ItestAltGnrcPrntParamInp>
  , ItestGnrcPrntParamInpObject
{

  public testGnrcPrntParamInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcPrntParamInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntParamInpObject<TRef>? As_RefGnrcPrntParamInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcPrntParamInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamInpObject<TRef>
{

  public testRefGnrcPrntParamInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltGnrcPrntParamInp
  : GqlpModelBase
  , ItestAltGnrcPrntParamInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntParamInpObject? As_AltGnrcPrntParamInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltGnrcPrntParamInpObject
  : GqlpModelBase
  , ItestAltGnrcPrntParamInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntParamInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
