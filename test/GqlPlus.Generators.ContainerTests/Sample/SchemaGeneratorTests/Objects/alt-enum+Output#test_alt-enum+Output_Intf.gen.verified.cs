//HintName: test_alt-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltEnumOutp
  : IGqlpInterfaceBase
{
  testEnumAltEnumOutp? AsEnumAltEnumOutpaltEnumOutp { get; }
  ItestAltEnumOutpObject? As_AltEnumOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltEnumOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumAltEnumOutp
{
  altEnumOutp,
}
