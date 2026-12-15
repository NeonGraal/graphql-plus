//HintName: test_constraint-field-obj+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-obj+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_obj_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstFieldObjDual
  : testRefCnstFieldObjDual<ItestAltCnstFieldObjDual>
  , ItestCnstFieldObjDual
{
  public ItestCnstFieldObjDualObject? As_CnstFieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstFieldObjDualObject
  : testRefCnstFieldObjDualObject<ItestAltCnstFieldObjDual>
  , ItestCnstFieldObjDualObject
{

  public testCnstFieldObjDualObject
    ( ItestAltCnstFieldObjDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstFieldObjDual<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjDual<TRef>
{
  public ItestRefCnstFieldObjDualObject<TRef>? As_RefCnstFieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstFieldObjDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldObjDualObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldObjDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstFieldObjDual
  : GqlpModelBase
  , ItestPrntCnstFieldObjDual
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldObjDualObject? As_PrntCnstFieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstFieldObjDualObject
  : GqlpModelBase
  , ItestPrntCnstFieldObjDualObject
{

  public testPrntCnstFieldObjDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstFieldObjDual
  : testPrntCnstFieldObjDual
  , ItestAltCnstFieldObjDual
{
  public ItestAltCnstFieldObjDualObject? As_AltCnstFieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstFieldObjDualObject
  : testPrntCnstFieldObjDualObject
  , ItestAltCnstFieldObjDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldObjDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
