//HintName: test_field-mod-Enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModEnumDual
  : GqlpModelBase
  , ItestFieldModEnumDual
{
  public ItestFieldModEnumDualObject? As_FieldModEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModEnumDualObject
  : GqlpModelBase
  , ItestFieldModEnumDualObject
{
  public IDictionary<testEnumFieldModEnumDual, string> Field { get; set; }

  public testFieldModEnumDualObject
    ( IDictionary<testEnumFieldModEnumDual, string> pfield
    )
  {
    Field = pfield;
  }
}
