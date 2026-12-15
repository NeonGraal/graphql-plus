//HintName: test_field-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumInp
  : GqlpModelBase
  , ItestFieldEnumInp
{
  public ItestFieldEnumInpObject? As_FieldEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumInpObject
  : GqlpModelBase
  , ItestFieldEnumInpObject
{
  public testEnumFieldEnumInp Field { get; set; }

  public testFieldEnumInpObject
    ( testEnumFieldEnumInp pfield
    )
  {
    Field = pfield;
  }
}
