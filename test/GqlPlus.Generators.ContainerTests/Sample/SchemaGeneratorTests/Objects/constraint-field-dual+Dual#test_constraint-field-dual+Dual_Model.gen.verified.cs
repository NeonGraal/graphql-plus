//HintName: test_constraint-field-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualDual
  : testRefCnstFieldDualDual<ItestAltCnstFieldDualDual>
  , ItestCnstFieldDualDual
{
  public ItestCnstFieldDualDualObject? As_CnstFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualDualObject
  : testRefCnstFieldDualDualObject<ItestAltCnstFieldDualDual>
  , ItestCnstFieldDualDualObject
{

  public testCnstFieldDualDualObject
    ( ItestAltCnstFieldDualDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualDual<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualDual<TRef>
{
  public ItestRefCnstFieldDualDualObject<TRef>? As_RefCnstFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualDualObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldDualDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualDual
  : GqlpModelBase
  , ItestPrntCnstFieldDualDual
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldDualDualObject? As_PrntCnstFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualDualObject
  : GqlpModelBase
  , ItestPrntCnstFieldDualDualObject
{

  public testPrntCnstFieldDualDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualDual
  : testPrntCnstFieldDualDual
  , ItestAltCnstFieldDualDual
{
  public ItestAltCnstFieldDualDualObject? As_AltCnstFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualDualObject
  : testPrntCnstFieldDualDualObject
  , ItestAltCnstFieldDualDualObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldDualDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
