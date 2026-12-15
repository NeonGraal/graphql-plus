//HintName: test_generic-parent-param+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-param+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntParamInp
  : ItestRefGnrcPrntParamInp<ItestAltGnrcPrntParamInp>
{
  ItestGnrcPrntParamInpObject? As_GnrcPrntParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntParamInpObject
  : ItestRefGnrcPrntParamInpObject<ItestAltGnrcPrntParamInp>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcPrntParamInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcPrntParamInpObject<TRef>? As_RefGnrcPrntParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcPrntParamInpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcPrntParamInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcPrntParamInpObject? As_AltGnrcPrntParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcPrntParamInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
