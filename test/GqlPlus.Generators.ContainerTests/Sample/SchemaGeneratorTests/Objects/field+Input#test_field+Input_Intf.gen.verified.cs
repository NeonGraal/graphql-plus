//HintName: test_field+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldInp
  : IGqlpInterfaceBase
{
  ItestFieldInpObject? As_FieldInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldInpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
