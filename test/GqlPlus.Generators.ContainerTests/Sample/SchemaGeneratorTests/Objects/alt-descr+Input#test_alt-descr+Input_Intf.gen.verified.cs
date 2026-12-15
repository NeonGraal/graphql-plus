//HintName: test_alt-descr+Input_Intf.gen.cs
// Generated from {CurrentDirectory}alt-descr+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDescrInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltDescrInpObject? As_AltDescrInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltDescrInpObject
  : IGqlpInterfaceBase
{
}
