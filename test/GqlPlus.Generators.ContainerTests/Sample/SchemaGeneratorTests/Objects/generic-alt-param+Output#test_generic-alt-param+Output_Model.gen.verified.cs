//HintName: test_generic-alt-param+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-param+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_param_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltParamOutp
  : GqlpModelBase
  , ItestGnrcAltParamOutp
{
  public ItestRefGnrcAltParamOutp<ItestAltGnrcAltParamOutp>? AsRefGnrcAltParamOutp { get; set; }
  public ItestGnrcAltParamOutpObject? As_GnrcAltParamOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltParamOutpObject
  : GqlpModelBase
  , ItestGnrcAltParamOutpObject
{

  public testGnrcAltParamOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltParamOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltParamOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltParamOutpObject<TRef>? As_RefGnrcAltParamOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltParamOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltParamOutpObject<TRef>
{

  public testRefGnrcAltParamOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcAltParamOutp
  : GqlpModelBase
  , ItestAltGnrcAltParamOutp
{
  public string? AsString { get; set; }
  public ItestAltGnrcAltParamOutpObject? As_AltGnrcAltParamOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltGnrcAltParamOutpObject
  : GqlpModelBase
  , ItestAltGnrcAltParamOutpObject
{
  public decimal Alt { get; set; }

  public testAltGnrcAltParamOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
