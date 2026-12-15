//HintName: test_constraint-alt-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDualDual
  : GqlpModelBase
  , ItestCnstAltDualDual
{
  public ItestRefCnstAltDualDual<ItestAltCnstAltDualDual>? AsRefCnstAltDualDual { get; set; }
  public ItestCnstAltDualDualObject? As_CnstAltDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDualDualObject
  : GqlpModelBase
  , ItestCnstAltDualDualObject
{

  public testCnstAltDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDualDual<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDualDualObject<TRef>? As_RefCnstAltDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDualDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualDualObject<TRef>
{

  public testRefCnstAltDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltDualDual
  : GqlpModelBase
  , ItestPrntCnstAltDualDual
{
  public string? AsString { get; set; }
  public ItestPrntCnstAltDualDualObject? As_PrntCnstAltDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltDualDualObject
  : GqlpModelBase
  , ItestPrntCnstAltDualDualObject
{

  public testPrntCnstAltDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltDualDual
  : testPrntCnstAltDualDual
  , ItestAltCnstAltDualDual
{
  public ItestAltCnstAltDualDualObject? As_AltCnstAltDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltDualDualObject
  : testPrntCnstAltDualDualObject
  , ItestAltCnstAltDualDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstAltDualDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
