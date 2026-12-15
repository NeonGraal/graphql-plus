//HintName: test_generic-field-arg+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldArgInp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcFieldArgInpObject<TType>? As_GnrcFieldArgInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldArgInpObject<TType>
  : IGqlpInterfaceBase
{
  ItestRefGnrcFieldArgInp<TType> Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcFieldArgInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcFieldArgInpObject<TRef>? As_RefGnrcFieldArgInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcFieldArgInpObject<TRef>
  : IGqlpInterfaceBase
{
}
