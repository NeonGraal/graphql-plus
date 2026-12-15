//HintName: test_generic-field-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualDual
  : GqlpModelBase
  , ItestGnrcFieldDualDual
{
  public ItestGnrcFieldDualDualObject? As_GnrcFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualDualObject
  : GqlpModelBase
  , ItestGnrcFieldDualDualObject
{
  public ItestRefGnrcFieldDualDual<ItestAltGnrcFieldDualDual> Field { get; set; }

  public testGnrcFieldDualDualObject
    ( ItestRefGnrcFieldDualDual<ItestAltGnrcFieldDualDual> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldDualDualObject<TRef>? As_RefGnrcFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualDualObject<TRef>
{

  public testRefGnrcFieldDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualDual
  : GqlpModelBase
  , ItestAltGnrcFieldDualDual
{
  public string? AsString { get; set; }
  public ItestAltGnrcFieldDualDualObject? As_AltGnrcFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualDualObject
  : GqlpModelBase
  , ItestAltGnrcFieldDualDualObject
{
  public decimal Alt { get; set; }

  public testAltGnrcFieldDualDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
