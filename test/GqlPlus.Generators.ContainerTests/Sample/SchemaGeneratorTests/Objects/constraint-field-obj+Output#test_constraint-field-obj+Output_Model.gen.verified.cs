//HintName: test_constraint-field-obj+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-obj+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_obj_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldObjOutp
  : testRefCnstFieldObjOutp<ItestAltCnstFieldObjOutp>
  , ItestCnstFieldObjOutp
{
  public ItestCnstFieldObjOutpObject? As_CnstFieldObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldObjOutpObject
  : testRefCnstFieldObjOutpObject<ItestAltCnstFieldObjOutp>
  , ItestCnstFieldObjOutpObject
{

  public testCnstFieldObjOutpObject
    ( ItestAltCnstFieldObjOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldObjOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjOutp<TRef>
{
  public ItestRefCnstFieldObjOutpObject<TRef>? As_RefCnstFieldObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldObjOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldObjOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldObjOutp
  : GqlpModelBase
  , ItestPrntCnstFieldObjOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldObjOutpObject? As_PrntCnstFieldObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldObjOutpObject
  : GqlpModelBase
  , ItestPrntCnstFieldObjOutpObject
{

  public testPrntCnstFieldObjOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldObjOutp
  : testPrntCnstFieldObjOutp
  , ItestAltCnstFieldObjOutp
{
  public ItestAltCnstFieldObjOutpObject? As_AltCnstFieldObjOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldObjOutpObject
  : testPrntCnstFieldObjOutpObject
  , ItestAltCnstFieldObjOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldObjOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
