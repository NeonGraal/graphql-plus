//HintName: test_alt-enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltEnumInp
  : IGqlpInterfaceBase
{
  testEnumAltEnumInp? AsEnumAltEnumInpaltEnumInp { get; }
  ItestAltEnumInpObject? As_AltEnumInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltEnumInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumAltEnumInp
{
  altEnumInp,
}
