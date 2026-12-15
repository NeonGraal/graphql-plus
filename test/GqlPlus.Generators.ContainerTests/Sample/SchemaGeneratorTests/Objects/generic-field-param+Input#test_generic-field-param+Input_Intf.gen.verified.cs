//HintName: test_generic-field-param+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-param+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldParamInp
  : IGqlpInterfaceBase
{
  ItestGnrcFieldParamInpObject? As_GnrcFieldParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldParamInpObject
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldParamInp<ItestAltGnrcFieldParamInp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldParamInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldParamInpObject<TRef>? As_RefGnrcFieldParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcFieldParamInpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldParamInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcFieldParamInpObject? As_AltGnrcFieldParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcFieldParamInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
