//HintName: test_field-mod-Enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModEnumOutp
  : GqlpModelBase
  , ItestFieldModEnumOutp
{
  public ItestFieldModEnumOutpObject? As_FieldModEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModEnumOutpObject
  : GqlpModelBase
  , ItestFieldModEnumOutpObject
{
  public IDictionary<testEnumFieldModEnumOutp, string> Field { get; set; }

  public testFieldModEnumOutpObject
    ( IDictionary<testEnumFieldModEnumOutp, string> pfield
    )
  {
    Field = pfield;
  }
}
