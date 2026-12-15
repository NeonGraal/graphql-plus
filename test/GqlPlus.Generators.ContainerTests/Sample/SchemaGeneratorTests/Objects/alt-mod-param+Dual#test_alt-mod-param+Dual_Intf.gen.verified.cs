//HintName: test_alt-mod-param+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModParamDual<TMod>
  : IGqlpInterfaceBase
{
  IDictionary<TMod, ItestAltAltModParamDual>? AsAltAltModParamDual { get; }
  ItestAltModParamDualObject<TMod>? As_AltModParamDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModParamDualObject<TMod>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModParamDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltModParamDualObject? As_AltAltModParamDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModParamDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
