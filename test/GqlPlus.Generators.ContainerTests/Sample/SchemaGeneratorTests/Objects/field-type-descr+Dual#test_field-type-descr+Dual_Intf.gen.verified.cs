//HintName: test_field-type-descr+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldTypeDescrDual
  : IGqlpInterfaceBase
{
  ItestFieldTypeDescrDualObject? As_FieldTypeDescrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldTypeDescrDualObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
