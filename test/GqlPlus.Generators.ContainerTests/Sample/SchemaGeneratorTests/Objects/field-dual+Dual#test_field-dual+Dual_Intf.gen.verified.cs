//HintName: test_field-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDualDual
  : IGqlpInterfaceBase
{
  ItestFieldDualDualObject? As_FieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDualDualObject
  : IGqlpInterfaceBase
{
  ItestFldFieldDualDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldDualDualObject? As_FldFieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldDualDualObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
