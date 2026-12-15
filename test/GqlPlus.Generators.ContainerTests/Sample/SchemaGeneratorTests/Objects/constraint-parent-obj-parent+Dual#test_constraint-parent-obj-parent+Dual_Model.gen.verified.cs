//HintName: test_constraint-parent-obj-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-obj-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_obj_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntObjPrntDual
  : testRefCnstPrntObjPrntDual<ItestAltCnstPrntObjPrntDual>
  , ItestCnstPrntObjPrntDual
{
  public ItestCnstPrntObjPrntDualObject? As_CnstPrntObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntObjPrntDualObject
  : testRefCnstPrntObjPrntDualObject<ItestAltCnstPrntObjPrntDual>
  , ItestCnstPrntObjPrntDualObject
{

  public testCnstPrntObjPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntObjPrntDual<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntObjPrntDual<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntObjPrntDualObject<TRef>? As_RefCnstPrntObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntObjPrntDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntObjPrntDualObject<TRef>
{

  public testRefCnstPrntObjPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntObjPrntDual
  : GqlpModelBase
  , ItestPrntCnstPrntObjPrntDual
{
  public string? AsString { get; set; }
  public ItestPrntCnstPrntObjPrntDualObject? As_PrntCnstPrntObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntObjPrntDualObject
  : GqlpModelBase
  , ItestPrntCnstPrntObjPrntDualObject
{

  public testPrntCnstPrntObjPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntObjPrntDual
  : testPrntCnstPrntObjPrntDual
  , ItestAltCnstPrntObjPrntDual
{
  public ItestAltCnstPrntObjPrntDualObject? As_AltCnstPrntObjPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntObjPrntDualObject
  : testPrntCnstPrntObjPrntDualObject
  , ItestAltCnstPrntObjPrntDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntObjPrntDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
