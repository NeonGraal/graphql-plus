//HintName: test_alt-enum+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltEnumDual
  : IGqlpInterfaceBase
{
  testEnumAltEnumDual? AsEnumAltEnumDualaltEnumDual { get; }
  ItestAltEnumDualObject? As_AltEnumDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltEnumDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumAltEnumDual
{
  altEnumDual,
}
