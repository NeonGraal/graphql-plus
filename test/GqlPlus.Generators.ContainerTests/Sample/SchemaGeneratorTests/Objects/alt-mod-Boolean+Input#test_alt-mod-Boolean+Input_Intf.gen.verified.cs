//HintName: test_alt-mod-Boolean+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolInp
  : IGqlpInterfaceBase
{
  IDictionary<bool, ItestAltAltModBoolInp>? AsAltAltModBoolInp { get; }
  ItestAltModBoolInpObject? As_AltModBoolInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltModBoolInpObject? As_AltAltModBoolInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolInpObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
