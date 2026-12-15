//HintName: test_constraint-field-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualOutp
  : testRefCnstFieldDualOutp<ItestAltCnstFieldDualOutp>
  , ItestCnstFieldDualOutp
{
  public ItestCnstFieldDualOutpObject? As_CnstFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDualOutpObject
  : testRefCnstFieldDualOutpObject<ItestAltCnstFieldDualOutp>
  , ItestCnstFieldDualOutpObject
{

  public testCnstFieldDualOutpObject
    ( ItestAltCnstFieldDualOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualOutp<TRef>
{
  public ItestRefCnstFieldDualOutpObject<TRef>? As_RefCnstFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDualOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDualOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldDualOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualOutp
  : GqlpModelBase
  , ItestPrntCnstFieldDualOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstFieldDualOutpObject? As_PrntCnstFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstFieldDualOutpObject
  : GqlpModelBase
  , ItestPrntCnstFieldDualOutpObject
{

  public testPrntCnstFieldDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualOutp
  : testPrntCnstFieldDualOutp
  , ItestAltCnstFieldDualOutp
{
  public ItestAltCnstFieldDualOutpObject? As_AltCnstFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstFieldDualOutpObject
  : testPrntCnstFieldDualOutpObject
  , ItestAltCnstFieldDualOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstFieldDualOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
