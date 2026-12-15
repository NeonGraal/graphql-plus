//HintName: test_generic-field-dual+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualInp
  : GqlpModelBase
  , ItestGnrcFieldDualInp
{
  public ItestGnrcFieldDualInpObject? As_GnrcFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualInpObject
  : GqlpModelBase
  , ItestGnrcFieldDualInpObject
{
  public ItestRefGnrcFieldDualInp<ItestAltGnrcFieldDualInp> Field { get; set; }

  public testGnrcFieldDualInpObject
    ( ItestRefGnrcFieldDualInp<ItestAltGnrcFieldDualInp> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldDualInpObject<TRef>? As_RefGnrcFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualInpObject<TRef>
{

  public testRefGnrcFieldDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualInp
  : GqlpModelBase
  , ItestAltGnrcFieldDualInp
{
  public string? AsString { get; set; }
  public ItestAltGnrcFieldDualInpObject? As_AltGnrcFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualInpObject
  : GqlpModelBase
  , ItestAltGnrcFieldDualInpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcFieldDualInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
