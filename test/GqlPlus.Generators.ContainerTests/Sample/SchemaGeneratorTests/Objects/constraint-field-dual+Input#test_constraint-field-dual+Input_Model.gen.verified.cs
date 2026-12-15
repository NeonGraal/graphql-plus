//HintName: test_constraint-field-dual+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualInp
  : testRefCnstFieldDualInp<ItestAltCnstFieldDualInp>
  , ItestCnstFieldDualInp
{
  public ItestCnstFieldDualInpObject? As_CnstFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualInpObject
  : testRefCnstFieldDualInpObject<ItestAltCnstFieldDualInp>
  , ItestCnstFieldDualInpObject
{

  public testCnstFieldDualInpObject
    ( ItestAltCnstFieldDualInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualInp<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualInp<TRef>
{
  public ItestRefCnstFieldDualInpObject<TRef>? As_RefCnstFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualInpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualInpObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldDualInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualInp
  : GqlpModelBase
  , ItestPrntCnstFieldDualInp
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldDualInpObject? As_PrntCnstFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualInpObject
  : GqlpModelBase
  , ItestPrntCnstFieldDualInpObject
{

  public testPrntCnstFieldDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualInp
  : testPrntCnstFieldDualInp
  , ItestAltCnstFieldDualInp
{
  public ItestAltCnstFieldDualInpObject? As_AltCnstFieldDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualInpObject
  : testPrntCnstFieldDualInpObject
  , ItestAltCnstFieldDualInpObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldDualInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
