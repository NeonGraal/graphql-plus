//HintName: test_parent-field+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldDual
  : testRefPrntFieldDual
  , ItestPrntFieldDual
{
  public ItestPrntFieldDualObject? As_PrntFieldDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldDualObject
  : testRefPrntFieldDualObject
  , ItestPrntFieldDualObject
{
  public decimal Field { get; set; }

  public testPrntFieldDualObject
    ( decimal pparent
    , decimal pfield
    ) : base(pparent)
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldDual
  : GqlpModelBase
  , ItestRefPrntFieldDual
{
  public string? AsString { get; set; }
  public ItestRefPrntFieldDualObject? As_RefPrntFieldDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldDualObject
  : GqlpModelBase
  , ItestRefPrntFieldDualObject
{
  public decimal Parent { get; set; }

  public testRefPrntFieldDualObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
