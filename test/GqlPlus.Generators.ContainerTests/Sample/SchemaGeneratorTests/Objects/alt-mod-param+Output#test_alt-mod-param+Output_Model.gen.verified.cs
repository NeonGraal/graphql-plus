//HintName: test_alt-mod-param+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModParamOutp<TMod>
  : GqlpModelBase
  , ItestAltModParamOutp<TMod>
{
  public IDictionary<TMod, ItestAltAltModParamOutp>? AsAltAltModParamOutp { get; set; }
  public ItestAltModParamOutpObject<TMod>? As_AltModParamOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModParamOutpObject<TMod>
  : GqlpModelBase
  , ItestAltModParamOutpObject<TMod>
{

  public testAltModParamOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModParamOutp
  : GqlpModelBase
  , ItestAltAltModParamOutp
{
  public string? AsString { get; set; }
  public ItestAltAltModParamOutpObject? As_AltAltModParamOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModParamOutpObject
  : GqlpModelBase
  , ItestAltAltModParamOutpObject
{
  public decimal Alt { get; set; }

  public testAltAltModParamOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
