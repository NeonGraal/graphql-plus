//HintName: test_field-type-descr+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldTypeDescrInp
  : GqlpModelBase
  , ItestFieldTypeDescrInp
{
  public ItestFieldTypeDescrInpObject? As_FieldTypeDescrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldTypeDescrInpObject
  : GqlpModelBase
  , ItestFieldTypeDescrInpObject
{
  public decimal Field { get; set; }

  public testFieldTypeDescrInpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
