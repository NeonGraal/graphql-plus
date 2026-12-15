//HintName: test_constraint-field-obj+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-obj+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_obj_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldObjInp
  : testRefCnstFieldObjInp<ItestAltCnstFieldObjInp>
  , ItestCnstFieldObjInp
{
  public ItestCnstFieldObjInpObject? As_CnstFieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldObjInpObject
  : testRefCnstFieldObjInpObject<ItestAltCnstFieldObjInp>
  , ItestCnstFieldObjInpObject
{

  public testCnstFieldObjInpObject
    ( ItestAltCnstFieldObjInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldObjInp<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjInp<TRef>
{
  public ItestRefCnstFieldObjInpObject<TRef>? As_RefCnstFieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldObjInpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjInpObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldObjInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldObjInp
  : GqlpModelBase
  , ItestPrntCnstFieldObjInp
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldObjInpObject? As_PrntCnstFieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldObjInpObject
  : GqlpModelBase
  , ItestPrntCnstFieldObjInpObject
{

  public testPrntCnstFieldObjInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldObjInp
  : testPrntCnstFieldObjInp
  , ItestAltCnstFieldObjInp
{
  public ItestAltCnstFieldObjInpObject? As_AltCnstFieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldObjInpObject
  : testPrntCnstFieldObjInpObject
  , ItestAltCnstFieldObjInpObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldObjInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
