//HintName: test_field-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldEnumOutp
  : GqlpModelBase
  , ItestFieldEnumOutp
{
  public ItestFieldEnumOutpObject? As_FieldEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldEnumOutpObject
  : GqlpModelBase
  , ItestFieldEnumOutpObject
{
  public testEnumFieldEnumOutp Field { get; set; }

  public testFieldEnumOutpObject
    ( testEnumFieldEnumOutp pfield
    )
  {
    Field = pfield;
  }
}
