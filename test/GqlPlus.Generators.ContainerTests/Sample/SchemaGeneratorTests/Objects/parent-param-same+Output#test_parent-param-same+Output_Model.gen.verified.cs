//HintName: test_parent-param-same+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-same+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_same_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamSameOutp<TA>
  : testRefPrntParamSameOutp<TA>
  , ItestPrntParamSameOutp<TA>
{
  public ItestPrntParamSameOutpObject<TA>? As_PrntParamSameOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamSameOutpObject<TA>
  : testRefPrntParamSameOutpObject<TA>
  , ItestPrntParamSameOutpObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamSameOutpObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamSameOutp<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameOutp<TA>
{
  public TA? Asa { get; set; }
  public ItestRefPrntParamSameOutpObject<TA>? As_RefPrntParamSameOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamSameOutpObject<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameOutpObject<TA>
{

  public testRefPrntParamSameOutpObject
    ()
  {
  }
}
