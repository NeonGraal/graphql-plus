//HintName: test_alt-simple+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltSmplInpObject? As_AltSmplInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplInpObject
  : IGqlpInterfaceBase
{
}
