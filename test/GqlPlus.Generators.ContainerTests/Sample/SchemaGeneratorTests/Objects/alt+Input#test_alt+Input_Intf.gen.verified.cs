//HintName: test_alt+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltInp
  : IGqlpInterfaceBase
{
  ItestAltAltInp? AsAltAltInp { get; }
  ItestAltInpObject? As_AltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltInpObject? As_AltAltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
