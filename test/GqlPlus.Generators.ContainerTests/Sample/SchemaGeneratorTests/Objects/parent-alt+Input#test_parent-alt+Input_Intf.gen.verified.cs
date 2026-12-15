//HintName: test_parent-alt+Input_Intf.gen.cs
// Generated from {CurrentDirectory}parent-alt+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntAltInp
  : ItestRefPrntAltInp
{
  decimal? AsNumber { get; }
  ItestPrntAltInpObject? As_PrntAltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntAltInpObject
  : ItestRefPrntAltInpObject
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntAltInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestRefPrntAltInpObject? As_RefPrntAltInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefPrntAltInpObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
