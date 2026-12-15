//HintName: test_input-field-Enum_Model.gen.cs
// Generated from {CurrentDirectory}input-field-Enum.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldEnum
  : GqlpModelBase
  , ItestInpFieldEnum
{
  public ItestInpFieldEnumObject? As_InpFieldEnum { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldEnumObject
  : GqlpModelBase
  , ItestInpFieldEnumObject
{
  public testEnumInpFieldEnum Field { get; set; }

  public testInpFieldEnumObject
    ( testEnumInpFieldEnum pfield
    )
  {
    Field = pfield;
  }
}
