//HintName: test_generic-parent-param-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-param-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamPrntDual
  : testRefGnrcPrntParamPrntDual<ItestAltGnrcPrntParamPrntDual>
  , ItestGnrcPrntParamPrntDual
{
  public ItestGnrcPrntParamPrntDualObject? As_GnrcPrntParamPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamPrntDualObject
  : testRefGnrcPrntParamPrntDualObject<ItestAltGnrcPrntParamPrntDual>
  , ItestGnrcPrntParamPrntDualObject
{

  public testGnrcPrntParamPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamPrntDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamPrntDual<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefGnrcPrntParamPrntDualObject<TRef>? As_RefGnrcPrntParamPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamPrntDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamPrntDualObject<TRef>
{

  public testRefGnrcPrntParamPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamPrntDual
  : GqlpModelBase
  , ItestAltGnrcPrntParamPrntDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntParamPrntDualObject? As_AltGnrcPrntParamPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamPrntDualObject
  : GqlpModelBase
  , ItestAltGnrcPrntParamPrntDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntParamPrntDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
