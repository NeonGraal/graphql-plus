//HintName: test_input-field-Number_Model.gen.cs
// Generated from {CurrentDirectory}input-field-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInpFieldNmbr
  : GqlpModelBase
  , ItestInpFieldNmbr
{
  public ItestInpFieldNmbrObject? As_InpFieldNmbr { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInpFieldNmbrObject
  : GqlpModelBase
  , ItestInpFieldNmbrObject
{
  public decimal Field { get; set; }

  public testInpFieldNmbrObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
