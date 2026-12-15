//HintName: test_generic-parent-param-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-param-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamPrntInp
  : testRefGnrcPrntParamPrntInp<ItestAltGnrcPrntParamPrntInp>
  , ItestGnrcPrntParamPrntInp
{
  public ItestGnrcPrntParamPrntInpObject? As_GnrcPrntParamPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamPrntInpObject
  : testRefGnrcPrntParamPrntInpObject<ItestAltGnrcPrntParamPrntInp>
  , ItestGnrcPrntParamPrntInpObject
{

  public testGnrcPrntParamPrntInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamPrntInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamPrntInp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefGnrcPrntParamPrntInpObject<TRef>? As_RefGnrcPrntParamPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamPrntInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamPrntInpObject<TRef>
{

  public testRefGnrcPrntParamPrntInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamPrntInp
  : GqlpModelBase
  , ItestAltGnrcPrntParamPrntInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntParamPrntInpObject? As_AltGnrcPrntParamPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamPrntInpObject
  : GqlpModelBase
  , ItestAltGnrcPrntParamPrntInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntParamPrntInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
