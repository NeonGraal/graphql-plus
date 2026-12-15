//HintName: test_parent-descr+Input_Intf.gen.cs
// Generated from {CurrentDirectory}parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDescrInp
  : ItestRefPrntDescrInp
{
  ItestPrntDescrInpObject? As_PrntDescrInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDescrInpObject
  : ItestRefPrntDescrInpObject
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntDescrInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntDescrInpObject? As_RefPrntDescrInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefPrntDescrInpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
