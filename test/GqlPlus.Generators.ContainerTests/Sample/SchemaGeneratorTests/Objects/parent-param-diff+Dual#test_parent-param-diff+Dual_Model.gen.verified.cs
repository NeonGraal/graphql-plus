//HintName: test_parent-param-diff+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-diff+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_diff_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamDiffDual<TA>
  : testRefPrntParamDiffDual<TA>
  , ItestPrntParamDiffDual<TA>
{
  public ItestPrntParamDiffDualObject<TA>? As_PrntParamDiffDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamDiffDualObject<TA>
  : testRefPrntParamDiffDualObject<TA>
  , ItestPrntParamDiffDualObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamDiffDualObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamDiffDual<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffDual<TB>
{
  public TB? Asb { get; set; }
  public ItestRefPrntParamDiffDualObject<TB>? As_RefPrntParamDiffDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamDiffDualObject<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffDualObject<TB>
{

  public testRefPrntParamDiffDualObject
    ()
  {
  }
}
