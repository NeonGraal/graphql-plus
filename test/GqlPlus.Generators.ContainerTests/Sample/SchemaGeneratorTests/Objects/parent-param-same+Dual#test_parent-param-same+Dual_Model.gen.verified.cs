//HintName: test_parent-param-same+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-param-same+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_same_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamSameDual<TA>
  : testRefPrntParamSameDual<TA>
  , ItestPrntParamSameDual<TA>
{
  public ItestPrntParamSameDualObject<TA>? As_PrntParamSameDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntParamSameDualObject<TA>
  : testRefPrntParamSameDualObject<TA>
  , ItestPrntParamSameDualObject<TA>
{
  public TA Field { get; set; }

  public testPrntParamSameDualObject
    ( TA pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamSameDual<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameDual<TA>
{
  public TA? Asa { get; set; }
  public ItestRefPrntParamSameDualObject<TA>? As_RefPrntParamSameDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntParamSameDualObject<TA>
  : GqlpModelBase
  , ItestRefPrntParamSameDualObject<TA>
{

  public testRefPrntParamSameDualObject
    ()
  {
  }
}
