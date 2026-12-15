//HintName: test_generic-field-dual+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldDualOutp
  : IGqlpInterfaceBase
{
  ItestGnrcFieldDualOutpObject? As_GnrcFieldDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldDualOutpObject
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldDualOutp<ItestAltGnrcFieldDualOutp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldDualOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldDualOutpObject<TRef>? As_RefGnrcFieldDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldDualOutpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldDualOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcFieldDualOutpObject? As_AltGnrcFieldDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldDualOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
