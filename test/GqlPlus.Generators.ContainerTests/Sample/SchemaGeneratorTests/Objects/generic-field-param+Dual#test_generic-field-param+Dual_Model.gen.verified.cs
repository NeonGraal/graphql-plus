//HintName: test_generic-field-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_param_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcFieldParamDual
  : GqlpModelBase
  , ItestGnrcFieldParamDual
{
  public ItestGnrcFieldParamDualObject? As_GnrcFieldParamDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcFieldParamDualObject
  : GqlpModelBase
  , ItestGnrcFieldParamDualObject
{
  public ItestRefGnrcFieldParamDual<ItestAltGnrcFieldParamDual> Field { get; set; }

  public testGnrcFieldParamDualObject
    ( ItestRefGnrcFieldParamDual<ItestAltGnrcFieldParamDual> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcFieldParamDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldParamDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldParamDualObject<TRef>? As_RefGnrcFieldParamDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcFieldParamDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldParamDualObject<TRef>
{

  public testRefGnrcFieldParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltGnrcFieldParamDual
  : GqlpModelBase
  , ItestAltGnrcFieldParamDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcFieldParamDualObject? As_AltGnrcFieldParamDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltGnrcFieldParamDualObject
  : GqlpModelBase
  , ItestAltGnrcFieldParamDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcFieldParamDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
