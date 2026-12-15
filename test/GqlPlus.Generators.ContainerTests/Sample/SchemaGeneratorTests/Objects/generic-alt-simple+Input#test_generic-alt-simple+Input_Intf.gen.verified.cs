//HintName: test_generic-alt-simple+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltSmplInp
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltSmplInp<string>? AsRefGnrcAltSmplInp { get; }
  ItestGnrcAltSmplInpObject? As_GnrcAltSmplInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltSmplInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltSmplInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltSmplInpObject<TRef>? As_RefGnrcAltSmplInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltSmplInpObject<TRef>
  : IGqlpInterfaceBase
{
}
