//HintName: test_generic-field-param+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-param+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_param_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldParamOutp
  : IGqlpInterfaceBase
{
  ItestGnrcFieldParamOutpObject? As_GnrcFieldParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldParamOutpObject
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldParamOutp<ItestAltGnrcFieldParamOutp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldParamOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldParamOutpObject<TRef>? As_RefGnrcFieldParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldParamOutpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldParamOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcFieldParamOutpObject? As_AltGnrcFieldParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldParamOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
