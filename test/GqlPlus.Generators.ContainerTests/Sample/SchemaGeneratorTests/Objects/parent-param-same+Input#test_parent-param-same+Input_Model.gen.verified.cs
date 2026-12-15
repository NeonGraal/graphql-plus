//HintName: test_parent-param-same+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-same+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_same_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntParamSameInp<TA>
  : testRefPrntParamSameInp<TA>
  , ItestPrntParamSameInp<TA>
{
  public ItestPrntParamSameInpObject<TA>? As_PrntParamSameInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntParamSameInpObject<TA>
  : testRefPrntParamSameInpObject<TA>
  , ItestPrntParamSameInpObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamSameInpObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntParamSameInp<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameInp<TA>
{
  public TA? Asa { get; set; }
  public ItestRefPrntParamSameInpObject<TA>? As_RefPrntParamSameInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntParamSameInpObject<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameInpObject<TA>
{

  public testRefPrntParamSameInpObject
    ()
  {
  }
}
