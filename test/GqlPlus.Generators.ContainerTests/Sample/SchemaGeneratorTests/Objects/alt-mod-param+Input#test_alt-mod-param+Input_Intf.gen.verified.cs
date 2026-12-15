//HintName: test_alt-mod-param+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModParamInp<TMod>
  : IGqlpInterfaceBase
{
  IDictionary<TMod, ItestAltAltModParamInp>? AsAltAltModParamInp { get; }
  ItestAltModParamInpObject<TMod>? As_AltModParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModParamInpObject<TMod>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModParamInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltModParamInpObject? As_AltAltModParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModParamInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
