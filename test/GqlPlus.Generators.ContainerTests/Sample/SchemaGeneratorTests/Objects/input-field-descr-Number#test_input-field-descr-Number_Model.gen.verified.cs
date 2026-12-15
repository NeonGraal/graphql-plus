//HintName: test_input-field-descr-Number_Model.gen.cs
// Generated from {CurrentDirectory}input-field-descr-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_descr_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldDescrNmbr
  : GqlpModelBase
  , ItestInpFieldDescrNmbr
{
  public ItestInpFieldDescrNmbrObject? As_InpFieldDescrNmbr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldDescrNmbrObject
  : GqlpModelBase
  , ItestInpFieldDescrNmbrObject
{
  public decimal Field { get; set; }

  public testInpFieldDescrNmbrObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
