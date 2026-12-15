//HintName: test_parent+Input_Intf.gen.cs
// Generated from {CurrentDirectory}parent+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntInp
  : ItestRefPrntInp
{
  ItestPrntInpObject? As_PrntInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntInpObject
  : ItestRefPrntInpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntInpObject? As_RefPrntInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntInpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
