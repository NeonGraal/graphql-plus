//HintName: test_generic-parent-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamDual
  : testRefGnrcPrntParamDual<ItestAltGnrcPrntParamDual>
  , ItestGnrcPrntParamDual
{
  public ItestGnrcPrntParamDualObject? As_GnrcPrntParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntParamDualObject
  : testRefGnrcPrntParamDualObject<ItestAltGnrcPrntParamDual>
  , ItestGnrcPrntParamDualObject
{

  public testGnrcPrntParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntParamDualObject<TRef>? As_RefGnrcPrntParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntParamDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntParamDualObject<TRef>
{

  public testRefGnrcPrntParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamDual
  : GqlpModelBase
  , ItestAltGnrcPrntParamDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcPrntParamDualObject? As_AltGnrcPrntParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcPrntParamDualObject
  : GqlpModelBase
  , ItestAltGnrcPrntParamDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcPrntParamDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
