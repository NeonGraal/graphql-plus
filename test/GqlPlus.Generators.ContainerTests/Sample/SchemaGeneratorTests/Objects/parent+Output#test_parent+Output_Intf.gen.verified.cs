//HintName: test_parent+Output_Intf.gen.cs
// Generated from {CurrentDirectory}parent+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutp
  : ItestRefPrntOutp
{
  ItestPrntOutpObject? As_PrntOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutpObject
  : ItestRefPrntOutpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntOutpObject? As_RefPrntOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntOutpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
