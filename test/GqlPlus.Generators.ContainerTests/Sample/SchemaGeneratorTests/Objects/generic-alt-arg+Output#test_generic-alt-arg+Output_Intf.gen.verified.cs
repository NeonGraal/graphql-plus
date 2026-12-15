//HintName: test_generic-alt-arg+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-arg+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_arg_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltArgOutp<TType>
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltArgOutp<TType>? AsRefGnrcAltArgOutp { get; }
  ItestGnrcAltArgOutpObject<TType>? As_GnrcAltArgOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltArgOutpObject<TType>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltArgOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltArgOutpObject<TRef>? As_RefGnrcAltArgOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltArgOutpObject<TRef>
  : IGqlpInterfaceBase
{
}
