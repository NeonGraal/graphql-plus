//HintName: test_field-value+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-value+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueInp
  : GqlpModelBase
  , ItestFieldValueInp
{
  public ItestFieldValueInpObject? As_FieldValueInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueInpObject
  : GqlpModelBase
  , ItestFieldValueInpObject
{
  public testEnumFieldValueInp Field { get; set; }

  public testFieldValueInpObject
    ( testEnumFieldValueInp pfield
    )
  {
    Field = pfield;
  }
}
