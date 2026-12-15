//HintName: test_constraint-parent-dual-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualPrntDual
  : testRefCnstPrntDualPrntDual<ItestAltCnstPrntDualPrntDual>
  , ItestCnstPrntDualPrntDual
{
  public ItestCnstPrntDualPrntDualObject? As_CnstPrntDualPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualPrntDualObject
  : testRefCnstPrntDualPrntDualObject<ItestAltCnstPrntDualPrntDual>
  , ItestCnstPrntDualPrntDualObject
{

  public testCnstPrntDualPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualPrntDual<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualPrntDual<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntDualPrntDualObject<TRef>? As_RefCnstPrntDualPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualPrntDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualPrntDualObject<TRef>
{

  public testRefCnstPrntDualPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualPrntDual
  : GqlpModelBase
  , ItestPrntCnstPrntDualPrntDual
{
  public string? AsString { get; set; }
  public ItestPrntCnstPrntDualPrntDualObject? As_PrntCnstPrntDualPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualPrntDualObject
  : GqlpModelBase
  , ItestPrntCnstPrntDualPrntDualObject
{

  public testPrntCnstPrntDualPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualPrntDual
  : testPrntCnstPrntDualPrntDual
  , ItestAltCnstPrntDualPrntDual
{
  public ItestAltCnstPrntDualPrntDualObject? As_AltCnstPrntDualPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualPrntDualObject
  : testPrntCnstPrntDualPrntDualObject
  , ItestAltCnstPrntDualPrntDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntDualPrntDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
