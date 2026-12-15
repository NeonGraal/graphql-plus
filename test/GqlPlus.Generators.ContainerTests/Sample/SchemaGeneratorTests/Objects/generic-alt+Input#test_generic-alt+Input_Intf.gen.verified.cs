//HintName: test_generic-alt+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltInp<TType>
  : IGqlpInterfaceBase
{
  TType? Astype { get; }
  ItestGnrcAltInpObject<TType>? As_GnrcAltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcAltInpObject<TType>
  : IGqlpInterfaceBase
{
}
