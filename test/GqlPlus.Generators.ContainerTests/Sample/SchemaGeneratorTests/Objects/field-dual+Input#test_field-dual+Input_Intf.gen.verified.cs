//HintName: test_field-dual+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldDualInp
  : IGqlpInterfaceBase
{
  ItestFieldDualInpObject? As_FieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldDualInpObject
  : IGqlpInterfaceBase
{
  ItestFldFieldDualInp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldFieldDualInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldDualInpObject? As_FldFieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldFieldDualInpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
