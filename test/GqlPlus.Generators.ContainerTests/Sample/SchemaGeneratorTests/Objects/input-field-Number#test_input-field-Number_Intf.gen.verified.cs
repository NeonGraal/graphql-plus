//HintName: test_input-field-Number_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-Number.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldNmbr
  : IGqlpInterfaceBase
{
  ItestInpFieldNmbrObject? As_InpFieldNmbr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldNmbrObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
