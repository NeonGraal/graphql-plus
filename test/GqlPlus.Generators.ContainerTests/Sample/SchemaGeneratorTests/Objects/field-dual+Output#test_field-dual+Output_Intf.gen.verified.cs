//HintName: test_field-dual+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDualOutp
  : IGqlpInterfaceBase
{
  ItestFieldDualOutpObject? As_FieldDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDualOutpObject
  : IGqlpInterfaceBase
{
  ItestFldFieldDualOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldDualOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldDualOutpObject? As_FldFieldDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldDualOutpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
