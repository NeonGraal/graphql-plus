//HintName: test_field+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldOutp
  : IGqlpInterfaceBase
{
  ItestFieldOutpObject? As_FieldOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldOutpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
