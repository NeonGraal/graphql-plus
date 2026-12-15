//HintName: test_input-field-Number-descr_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-Number-descr.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number_descr;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInpFieldNmbrDescr
  : IGqlpInterfaceBase
{
  ItestInpFieldNmbrDescrObject? As_InpFieldNmbrDescr { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInpFieldNmbrDescrObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
