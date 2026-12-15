//HintName: test_generic-enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}generic-enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_enum_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcEnumInp
  : IGqlpInterfaceBase
{
  ItestRefGnrcEnumInp<testEnumGnrcEnumInp>? AsEnumGnrcEnumInpgnrcEnumInp { get; }
  ItestGnrcEnumInpObject? As_GnrcEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcEnumInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcEnumInp<TType>
  : IGqlpInterfaceBase
{
  ItestRefGnrcEnumInpObject<TType>? As_RefGnrcEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcEnumInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumGnrcEnumInp
{
  gnrcEnumInp,
}
