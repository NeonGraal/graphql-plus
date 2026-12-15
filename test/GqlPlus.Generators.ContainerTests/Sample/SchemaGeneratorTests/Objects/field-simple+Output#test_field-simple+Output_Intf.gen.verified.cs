//HintName: test_field-simple+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-simple+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldSmplOutp
  : IGqlpInterfaceBase
{
  ItestFieldSmplOutpObject? As_FieldSmplOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldSmplOutpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
