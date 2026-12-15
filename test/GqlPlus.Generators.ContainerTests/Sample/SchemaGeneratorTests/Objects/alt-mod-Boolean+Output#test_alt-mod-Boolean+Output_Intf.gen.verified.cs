//HintName: test_alt-mod-Boolean+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolOutp
  : IGqlpInterfaceBase
{
  IDictionary<bool, ItestAltAltModBoolOutp>? AsAltAltModBoolOutp { get; }
  ItestAltModBoolOutpObject? As_AltModBoolOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltModBoolOutpObject? As_AltAltModBoolOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
