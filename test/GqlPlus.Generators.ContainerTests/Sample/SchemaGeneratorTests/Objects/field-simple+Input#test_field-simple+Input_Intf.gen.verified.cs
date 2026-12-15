//HintName: test_field-simple+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-simple+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldSmplInp
  : IGqlpInterfaceBase
{
  ItestFieldSmplInpObject? As_FieldSmplInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldSmplInpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
