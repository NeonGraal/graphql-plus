//HintName: test_parent-param-diff+Input_Intf.gen.cs
// Generated from {CurrentDirectory}parent-param-diff+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_param_diff_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntParamDiffInp<TA>
  : ItestRefPrntParamDiffInp<TA>
{
  ItestPrntParamDiffInpObject<TA>? As_PrntParamDiffInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntParamDiffInpObject<TA>
  : ItestRefPrntParamDiffInpObject<TA>
{
  TA Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntParamDiffInp<TB>
  : IGqlpInterfaceBase
{
  TB? Asb { get; }
  ItestRefPrntParamDiffInpObject<TB>? As_RefPrntParamDiffInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntParamDiffInpObject<TB>
  : IGqlpInterfaceBase
{
}
