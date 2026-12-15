//HintName: test_parent-param-diff+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-diff+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_diff_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamDiffInp<TA>
  : testRefPrntParamDiffInp<TA>
  , ItestPrntParamDiffInp<TA>
{
  public ItestPrntParamDiffInpObject<TA>? As_PrntParamDiffInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamDiffInpObject<TA>
  : testRefPrntParamDiffInpObject<TA>
  , ItestPrntParamDiffInpObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamDiffInpObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamDiffInp<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffInp<TB>
{
  public TB? Asb { get; set; }
  public ItestRefPrntParamDiffInpObject<TB>? As_RefPrntParamDiffInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamDiffInpObject<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffInpObject<TB>
{

  public testRefPrntParamDiffInpObject
    ()
  {
  }
}
