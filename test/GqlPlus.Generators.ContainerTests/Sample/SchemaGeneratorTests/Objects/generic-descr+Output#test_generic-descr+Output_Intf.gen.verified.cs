//HintName: test_generic-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcDescrOutp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcDescrOutpObject<TType>? As_GnrcDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcDescrOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
