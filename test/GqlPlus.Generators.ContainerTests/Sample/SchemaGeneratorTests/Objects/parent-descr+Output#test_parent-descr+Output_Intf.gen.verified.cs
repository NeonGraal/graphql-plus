//HintName: test_parent-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}parent-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDescrOutp
  : ItestRefPrntDescrOutp
{
  ItestPrntDescrOutpObject? As_PrntDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDescrOutpObject
  : ItestRefPrntDescrOutpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDescrOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDescrOutpObject? As_RefPrntDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntDescrOutpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
