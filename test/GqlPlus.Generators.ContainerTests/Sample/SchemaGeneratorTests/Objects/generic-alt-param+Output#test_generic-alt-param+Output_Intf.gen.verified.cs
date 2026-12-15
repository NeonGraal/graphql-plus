//HintName: test_generic-alt-param+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-param+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_param_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltParamOutp
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltParamOutp<ItestAltGnrcAltParamOutp>? AsRefGnrcAltParamOutp { get; }
  ItestGnrcAltParamOutpObject? As_GnrcAltParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltParamOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltParamOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltParamOutpObject<TRef>? As_RefGnrcAltParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltParamOutpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcAltParamOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcAltParamOutpObject? As_AltGnrcAltParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcAltParamOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
