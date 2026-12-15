//HintName: test_generic-alt-param+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-param+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_param_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltParamInp
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltParamInp<ItestAltGnrcAltParamInp>? AsRefGnrcAltParamInp { get; }
  ItestGnrcAltParamInpObject? As_GnrcAltParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltParamInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltParamInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltParamInpObject<TRef>? As_RefGnrcAltParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltParamInpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcAltParamInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcAltParamInpObject? As_AltGnrcAltParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcAltParamInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
