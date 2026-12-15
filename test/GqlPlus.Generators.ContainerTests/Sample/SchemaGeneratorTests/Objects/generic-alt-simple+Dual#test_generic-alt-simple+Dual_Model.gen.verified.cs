//HintName: test_generic-alt-simple+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcAltSmplDual
  : GqlpModelBase
  , ItestGnrcAltSmplDual
{
  public ItestRefGnrcAltSmplDual<string>? AsRefGnrcAltSmplDual { get; set; }
  public ItestGnrcAltSmplDualObject? As_GnrcAltSmplDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcAltSmplDualObject
  : GqlpModelBase
  , ItestGnrcAltSmplDualObject
{

  public testGnrcAltSmplDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcAltSmplDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltSmplDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltSmplDualObject<TRef>? As_RefGnrcAltSmplDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcAltSmplDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltSmplDualObject<TRef>
{

  public testRefGnrcAltSmplDualObject
    ()
  {
  }
}
