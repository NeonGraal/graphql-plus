//HintName: test_field-type-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldTypeDescrOutp
  : IGqlpInterfaceBase
{
  ItestFieldTypeDescrOutpObject? As_FieldTypeDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldTypeDescrOutpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
