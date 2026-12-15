//HintName: test_parent-alt+Output_Intf.gen.cs
// Generated from {CurrentDirectory}parent-alt+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntAltOutp
  : ItestRefPrntAltOutp
{
  decimal? AsNumber { get; }
  ItestPrntAltOutpObject? As_PrntAltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntAltOutpObject
  : ItestRefPrntAltOutpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntAltOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntAltOutpObject? As_RefPrntAltOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntAltOutpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
