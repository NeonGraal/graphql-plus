//HintName: test_input-field-descr-Number_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-descr-Number.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_descr_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldDescrNmbr
  : IGqlpInterfaceBase
{
  ItestInpFieldDescrNmbrObject? As_InpFieldDescrNmbr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldDescrNmbrObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
