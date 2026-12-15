//HintName: test_field-object+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-object+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjDual
  : IGqlpInterfaceBase
{
  ItestFieldObjDualObject? As_FieldObjDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjDualObject
  : IGqlpInterfaceBase
{
  ItestFldFieldObjDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldObjDualObject? As_FldFieldObjDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjDualObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
