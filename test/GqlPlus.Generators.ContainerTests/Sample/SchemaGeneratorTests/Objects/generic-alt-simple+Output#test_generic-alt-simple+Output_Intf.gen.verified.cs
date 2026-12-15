//HintName: test_generic-alt-simple+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltSmplOutp
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltSmplOutp<string>? AsRefGnrcAltSmplOutp { get; }
  ItestGnrcAltSmplOutpObject? As_GnrcAltSmplOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltSmplOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltSmplOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltSmplOutpObject<TRef>? As_RefGnrcAltSmplOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltSmplOutpObject<TRef>
  : IGqlpInterfaceBase
{
}
