//HintName: test_generic-field-arg+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldArgOutp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcFieldArgOutpObject<TType>? As_GnrcFieldArgOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldArgOutpObject<TType>
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldArgOutp<TType> Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcFieldArgOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldArgOutpObject<TRef>? As_RefGnrcFieldArgOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcFieldArgOutpObject<TRef>
  : IGqlpInterfaceBase
{
}
