//HintName: test_generic-alt+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltOutp<TType>
  : IGqlpInterfaceBase
{
  TType? Astype { get; }
  ItestGnrcAltOutpObject<TType>? As_GnrcAltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltOutpObject<TType>
  : IGqlpInterfaceBase
{
}
