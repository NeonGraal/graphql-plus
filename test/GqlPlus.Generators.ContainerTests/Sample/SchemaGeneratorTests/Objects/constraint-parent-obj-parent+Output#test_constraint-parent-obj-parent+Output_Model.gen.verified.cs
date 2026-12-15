//HintName: test_constraint-parent-obj-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-obj-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_obj_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntObjPrntOutp
  : testRefCnstPrntObjPrntOutp<ItestAltCnstPrntObjPrntOutp>
  , ItestCnstPrntObjPrntOutp
{
  public ItestCnstPrntObjPrntOutpObject? As_CnstPrntObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntObjPrntOutpObject
  : testRefCnstPrntObjPrntOutpObject<ItestAltCnstPrntObjPrntOutp>
  , ItestCnstPrntObjPrntOutpObject
{

  public testCnstPrntObjPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntObjPrntOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntObjPrntOutp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntObjPrntOutpObject<TRef>? As_RefCnstPrntObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntObjPrntOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntObjPrntOutpObject<TRef>
{

  public testRefCnstPrntObjPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntObjPrntOutp
  : GqlpModelBase
  , ItestPrntCnstPrntObjPrntOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstPrntObjPrntOutpObject? As_PrntCnstPrntObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntObjPrntOutpObject
  : GqlpModelBase
  , ItestPrntCnstPrntObjPrntOutpObject
{

  public testPrntCnstPrntObjPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntObjPrntOutp
  : testPrntCnstPrntObjPrntOutp
  , ItestAltCnstPrntObjPrntOutp
{
  public ItestAltCnstPrntObjPrntOutpObject? As_AltCnstPrntObjPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntObjPrntOutpObject
  : testPrntCnstPrntObjPrntOutpObject
  , ItestAltCnstPrntObjPrntOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntObjPrntOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
