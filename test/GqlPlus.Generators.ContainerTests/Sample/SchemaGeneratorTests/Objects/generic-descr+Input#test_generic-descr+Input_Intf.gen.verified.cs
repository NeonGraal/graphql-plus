//HintName: test_generic-descr+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-descr+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcDescrInp<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcDescrInpObject<TType>? As_GnrcDescrInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcDescrInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
