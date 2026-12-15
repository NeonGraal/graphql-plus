//HintName: test_alt-simple+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt-simple+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltSmplOutpObject? As_AltSmplOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplOutpObject
  : IGqlpInterfaceBase
{
}
