//HintName: test_parent-param-diff+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-diff+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_diff_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntParamDiffOutp<TA>
  : testRefPrntParamDiffOutp<TA>
  , ItestPrntParamDiffOutp<TA>
{
  public ItestPrntParamDiffOutpObject<TA>? As_PrntParamDiffOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntParamDiffOutpObject<TA>
  : testRefPrntParamDiffOutpObject<TA>
  , ItestPrntParamDiffOutpObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamDiffOutpObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntParamDiffOutp<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffOutp<TB>
{
  public TB? Asb { get; set; }
  public ItestRefPrntParamDiffOutpObject<TB>? As_RefPrntParamDiffOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntParamDiffOutpObject<TB>
  : GqlpModelBase
  , ItestRefPrntParamDiffOutpObject<TB>
{

  public testRefPrntParamDiffOutpObject
    ()
  {
  }
}
