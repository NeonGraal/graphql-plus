//HintName: test_generic-field+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldOutp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcFieldOutpObject<TType>? As_GnrcFieldOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
