//HintName: test_generic-alt-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltParamDual
  : GqlpModelBase
  , ItestGnrcAltParamDual
{
  public ItestRefGnrcAltParamDual<ItestAltGnrcAltParamDual>? AsRefGnrcAltParamDual { get; set; }
  public ItestGnrcAltParamDualObject? As_GnrcAltParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltParamDualObject
  : GqlpModelBase
  , ItestGnrcAltParamDualObject
{

  public testGnrcAltParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltParamDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltParamDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltParamDualObject<TRef>? As_RefGnrcAltParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltParamDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltParamDualObject<TRef>
{

  public testRefGnrcAltParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcAltParamDual
  : GqlpModelBase
  , ItestAltGnrcAltParamDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcAltParamDualObject? As_AltGnrcAltParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcAltParamDualObject
  : GqlpModelBase
  , ItestAltGnrcAltParamDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcAltParamDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
