//HintName: test_constraint-parent-dual-grandparent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-grandparent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_grandparent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndDual
  : testRefCnstPrntDualGrndDual<ItestAltCnstPrntDualGrndDual>
  , ItestCnstPrntDualGrndDual
{
  public ItestCnstPrntDualGrndDualObject? As_CnstPrntDualGrndDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndDualObject
  : testRefCnstPrntDualGrndDualObject<ItestAltCnstPrntDualGrndDual>
  , ItestCnstPrntDualGrndDualObject
{

  public testCnstPrntDualGrndDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndDual<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndDual<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntDualGrndDualObject<TRef>? As_RefCnstPrntDualGrndDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndDualObject<TRef>
{

  public testRefCnstPrntDualGrndDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndDual
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndDual
{
  public string? AsString { get; set; }
  public ItestGrndCnstPrntDualGrndDualObject? As_GrndCnstPrntDualGrndDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndDualObject
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndDualObject
{

  public testGrndCnstPrntDualGrndDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndDual
  : testGrndCnstPrntDualGrndDual
  , ItestPrntCnstPrntDualGrndDual
{
  public ItestPrntCnstPrntDualGrndDualObject? As_PrntCnstPrntDualGrndDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndDualObject
  : testGrndCnstPrntDualGrndDualObject
  , ItestPrntCnstPrntDualGrndDualObject
{

  public testPrntCnstPrntDualGrndDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndDual
  : testPrntCnstPrntDualGrndDual
  , ItestAltCnstPrntDualGrndDual
{
  public ItestAltCnstPrntDualGrndDualObject? As_AltCnstPrntDualGrndDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndDualObject
  : testPrntCnstPrntDualGrndDualObject
  , ItestAltCnstPrntDualGrndDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntDualGrndDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
