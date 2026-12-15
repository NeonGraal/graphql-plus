//HintName: test_output-parent-generic_Intf.gen.cs
// Generated from {CurrentDirectory}output-parent-generic.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_generic;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpPrntGnrc
  : IGqlpInterfaceBase
{
  ItestRefOutpPrntGnrc<testEnumOutpPrntGnrc>? AsEnumOutpPrntGnrcprnt_outpPrntGnrc { get; }
  ItestOutpPrntGnrcObject? As_OutpPrntGnrc { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpPrntGnrcObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefOutpPrntGnrc<TType>
  : IGqlpInterfaceBase
{
  ItestRefOutpPrntGnrcObject<TType>? As_RefOutpPrntGnrc { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefOutpPrntGnrcObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumOutpPrntGnrc
{
  prnt_outpPrntGnrc = testPrntOutpPrntGnrc.prnt_outpPrntGnrc,
  outpPrntGnrc,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntOutpPrntGnrc
{
  prnt_outpPrntGnrc,
}
