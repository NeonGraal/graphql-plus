//HintName: test_constraint-parent-dual-grandparent+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-grandparent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_grandparent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndInp
  : testRefCnstPrntDualGrndInp<ItestAltCnstPrntDualGrndInp>
  , ItestCnstPrntDualGrndInp
{
  public ItestCnstPrntDualGrndInpObject? As_CnstPrntDualGrndInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndInpObject
  : testRefCnstPrntDualGrndInpObject<ItestAltCnstPrntDualGrndInp>
  , ItestCnstPrntDualGrndInpObject
{

  public testCnstPrntDualGrndInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndInp<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndInp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntDualGrndInpObject<TRef>? As_RefCnstPrntDualGrndInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndInpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndInpObject<TRef>
{

  public testRefCnstPrntDualGrndInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndInp
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndInp
{
  public string? AsString { get; set; }
  public ItestGrndCnstPrntDualGrndInpObject? As_GrndCnstPrntDualGrndInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndInpObject
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndInpObject
{

  public testGrndCnstPrntDualGrndInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndInp
  : testGrndCnstPrntDualGrndInp
  , ItestPrntCnstPrntDualGrndInp
{
  public ItestPrntCnstPrntDualGrndInpObject? As_PrntCnstPrntDualGrndInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndInpObject
  : testGrndCnstPrntDualGrndInpObject
  , ItestPrntCnstPrntDualGrndInpObject
{

  public testPrntCnstPrntDualGrndInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndInp
  : testPrntCnstPrntDualGrndInp
  , ItestAltCnstPrntDualGrndInp
{
  public ItestAltCnstPrntDualGrndInpObject? As_AltCnstPrntDualGrndInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndInpObject
  : testPrntCnstPrntDualGrndInpObject
  , ItestAltCnstPrntDualGrndInpObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntDualGrndInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
