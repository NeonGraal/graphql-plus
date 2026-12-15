//HintName: test_constraint-alt-obj+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-obj+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_obj_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltObjOutp
  : GqlpModelBase
  , ItestCnstAltObjOutp
{
  public ItestRefCnstAltObjOutp<ItestAltCnstAltObjOutp>? AsRefCnstAltObjOutp { get; set; }
  public ItestCnstAltObjOutpObject? As_CnstAltObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltObjOutpObject
  : GqlpModelBase
  , ItestCnstAltObjOutpObject
{

  public testCnstAltObjOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltObjOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstAltObjOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltObjOutpObject<TRef>? As_RefCnstAltObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltObjOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltObjOutpObject<TRef>
{

  public testRefCnstAltObjOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltObjOutp
  : GqlpModelBase
  , ItestPrntCnstAltObjOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstAltObjOutpObject? As_PrntCnstAltObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltObjOutpObject
  : GqlpModelBase
  , ItestPrntCnstAltObjOutpObject
{

  public testPrntCnstAltObjOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltObjOutp
  : testPrntCnstAltObjOutp
  , ItestAltCnstAltObjOutp
{
  public ItestAltCnstAltObjOutpObject? As_AltCnstAltObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltObjOutpObject
  : testPrntCnstAltObjOutpObject
  , ItestAltCnstAltObjOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstAltObjOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
