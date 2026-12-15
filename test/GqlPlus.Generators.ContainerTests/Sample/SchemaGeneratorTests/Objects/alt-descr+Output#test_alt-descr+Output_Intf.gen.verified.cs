//HintName: test_alt-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDescrOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltDescrOutpObject? As_AltDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDescrOutpObject
  : IGqlpInterfaceBase
{
}
