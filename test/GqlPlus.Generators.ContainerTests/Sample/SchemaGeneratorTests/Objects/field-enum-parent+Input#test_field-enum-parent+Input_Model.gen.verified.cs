//HintName: test_field-enum-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumPrntInp
  : GqlpModelBase
  , ItestFieldEnumPrntInp
{
  public ItestFieldEnumPrntInpObject? As_FieldEnumPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumPrntInpObject
  : GqlpModelBase
  , ItestFieldEnumPrntInpObject
{
  public testEnumFieldEnumPrntInp Field { get; set; }

  public testFieldEnumPrntInpObject
    ( testEnumFieldEnumPrntInp pfield
    )
  {
    Field = pfield;
  }
}
