//HintName: test_generic-field+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldInp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcFieldInpObject<TType>? As_GnrcFieldInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcFieldInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
