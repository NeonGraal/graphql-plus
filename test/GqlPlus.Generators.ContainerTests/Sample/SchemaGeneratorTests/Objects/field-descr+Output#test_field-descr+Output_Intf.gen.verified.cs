//HintName: test_field-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrOutp
  : IGqlpInterfaceBase
{
  ItestFieldDescrOutpObject? As_FieldDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrOutpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
