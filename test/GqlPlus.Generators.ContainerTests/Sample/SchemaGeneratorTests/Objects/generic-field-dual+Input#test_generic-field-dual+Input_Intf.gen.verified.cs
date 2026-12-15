//HintName: test_generic-field-dual+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldDualInp
  : IGqlpInterfaceBase
{
  ItestGnrcFieldDualInpObject? As_GnrcFieldDualInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldDualInpObject
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldDualInp<ItestAltGnrcFieldDualInp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldDualInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldDualInpObject<TRef>? As_RefGnrcFieldDualInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldDualInpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldDualInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcFieldDualInpObject? As_AltGnrcFieldDualInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldDualInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
