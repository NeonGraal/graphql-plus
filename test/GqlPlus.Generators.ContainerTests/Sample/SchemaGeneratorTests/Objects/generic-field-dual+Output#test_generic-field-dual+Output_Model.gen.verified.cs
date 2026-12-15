//HintName: test_generic-field-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualOutp
  : GqlpModelBase
  , ItestGnrcFieldDualOutp
{
  public ItestGnrcFieldDualOutpObject? As_GnrcFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualOutpObject
  : GqlpModelBase
  , ItestGnrcFieldDualOutpObject
{
  public ItestRefGnrcFieldDualOutp<ItestAltGnrcFieldDualOutp> Field { get; set; }

  public testGnrcFieldDualOutpObject
    ( ItestRefGnrcFieldDualOutp<ItestAltGnrcFieldDualOutp> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldDualOutpObject<TRef>? As_RefGnrcFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldDualOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldDualOutpObject<TRef>
{

  public testRefGnrcFieldDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualOutp
  : GqlpModelBase
  , ItestAltGnrcFieldDualOutp
{
  public string? AsString { get; set; }
  public ItestAltGnrcFieldDualOutpObject? As_AltGnrcFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcFieldDualOutpObject
  : GqlpModelBase
  , ItestAltGnrcFieldDualOutpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcFieldDualOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
