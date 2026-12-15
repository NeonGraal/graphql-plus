//HintName: test_generic-field-param+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldParamInp
  : GqlpModelBase
  , ItestGnrcFieldParamInp
{
  public ItestGnrcFieldParamInpObject? As_GnrcFieldParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldParamInpObject
  : GqlpModelBase
  , ItestGnrcFieldParamInpObject
{
  public ItestRefGnrcFieldParamInp<ItestAltGnrcFieldParamInp> Field { get; set; }

  public testGnrcFieldParamInpObject
    ( ItestRefGnrcFieldParamInp<ItestAltGnrcFieldParamInp> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldParamInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldParamInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldParamInpObject<TRef>? As_RefGnrcFieldParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldParamInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldParamInpObject<TRef>
{

  public testRefGnrcFieldParamInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldParamInp
  : GqlpModelBase
  , ItestAltGnrcFieldParamInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcFieldParamInpObject? As_AltGnrcFieldParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldParamInpObject
  : GqlpModelBase
  , ItestAltGnrcFieldParamInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcFieldParamInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
