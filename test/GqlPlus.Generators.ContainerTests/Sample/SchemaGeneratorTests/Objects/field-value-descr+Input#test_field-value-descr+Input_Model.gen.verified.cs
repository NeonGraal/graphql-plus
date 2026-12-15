//HintName: test_field-value-descr+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrInp
  : GqlpModelBase
  , ItestFieldValueDescrInp
{
  public ItestFieldValueDescrInpObject? As_FieldValueDescrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrInpObject
  : GqlpModelBase
  , ItestFieldValueDescrInpObject
{
  public testEnumFieldValueDescrInp Field { get; set; }

  public testFieldValueDescrInpObject
    ( testEnumFieldValueDescrInp pfield
    )
  {
    Field = pfield;
  }
}
