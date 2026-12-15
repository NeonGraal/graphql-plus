//HintName: test_field-enum-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldEnumPrntOutp
  : GqlpModelBase
  , ItestFieldEnumPrntOutp
{
  public ItestFieldEnumPrntOutpObject? As_FieldEnumPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldEnumPrntOutpObject
  : GqlpModelBase
  , ItestFieldEnumPrntOutpObject
{
  public testEnumFieldEnumPrntOutp Field { get; set; }

  public testFieldEnumPrntOutpObject
    ( testEnumFieldEnumPrntOutp pfield
    )
  {
    Field = pfield;
  }
}
