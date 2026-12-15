//HintName: test_alt+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltOutp
  : IGqlpInterfaceBase
{
  ItestAltAltOutp? AsAltAltOutp { get; }
  ItestAltOutpObject? As_AltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltOutpObject? As_AltAltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltOutpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
