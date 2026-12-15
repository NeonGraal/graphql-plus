//HintName: test_input-field-String_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-String.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_String;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldStr
  : IGqlpInterfaceBase
{
  ItestInpFieldStrObject? As_InpFieldStr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldStrObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
