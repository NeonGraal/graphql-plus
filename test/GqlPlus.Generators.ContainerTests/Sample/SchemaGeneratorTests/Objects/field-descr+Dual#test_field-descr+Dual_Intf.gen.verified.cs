//HintName: test_field-descr+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrDual
  : IGqlpInterfaceBase
{
  ItestFieldDescrDualObject? As_FieldDescrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrDualObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
