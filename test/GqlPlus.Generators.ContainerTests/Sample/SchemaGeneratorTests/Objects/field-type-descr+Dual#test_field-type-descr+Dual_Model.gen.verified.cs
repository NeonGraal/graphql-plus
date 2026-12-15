//HintName: test_field-type-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldTypeDescrDual
  : GqlpModelBase
  , ItestFieldTypeDescrDual
{
  public ItestFieldTypeDescrDualObject? As_FieldTypeDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldTypeDescrDualObject
  : GqlpModelBase
  , ItestFieldTypeDescrDualObject
{
  public decimal Field { get; set; }

  public testFieldTypeDescrDualObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
