//HintName: test_alt-mod-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModParamDual<TMod>
  : GqlpModelBase
  , ItestAltModParamDual<TMod>
{
  public IDictionary<TMod, ItestAltAltModParamDual>? AsAltAltModParamDual { get; set; }
  public ItestAltModParamDualObject<TMod>? As_AltModParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModParamDualObject<TMod>
  : GqlpModelBase
  , ItestAltModParamDualObject<TMod>
{

  public testAltModParamDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModParamDual
  : GqlpModelBase
  , ItestAltAltModParamDual
{
  public string? AsString { get; set; }
  public ItestAltAltModParamDualObject? As_AltAltModParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModParamDualObject
  : GqlpModelBase
  , ItestAltAltModParamDualObject
{
  public decimal Alt { get; set; }

  public testAltAltModParamDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
