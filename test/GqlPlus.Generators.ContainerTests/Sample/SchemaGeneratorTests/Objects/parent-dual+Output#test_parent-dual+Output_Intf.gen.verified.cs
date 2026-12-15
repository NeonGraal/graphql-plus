//HintName: test_parent-dual+Output_Intf.gen.cs
// Generated from {CurrentDirectory}parent-dual+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualOutp
  : ItestRefPrntDualOutp
{
  ItestPrntDualOutpObject? As_PrntDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDualOutpObject
  : ItestRefPrntDualOutpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDualOutpObject? As_RefPrntDualOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDualOutpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
