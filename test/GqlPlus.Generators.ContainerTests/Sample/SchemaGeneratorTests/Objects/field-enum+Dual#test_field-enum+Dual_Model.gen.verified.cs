//HintName: test_field-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumDual
  : GqlpModelBase
  , ItestFieldEnumDual
{
  public ItestFieldEnumDualObject? As_FieldEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldEnumDualObject
  : GqlpModelBase
  , ItestFieldEnumDualObject
{
  public testEnumFieldEnumDual Field { get; set; }

  public testFieldEnumDualObject
    ( testEnumFieldEnumDual pfield
    )
  {
    Field = pfield;
  }
}
