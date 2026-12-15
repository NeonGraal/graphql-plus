//HintName: test_field-value-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrDual
  : GqlpModelBase
  , ItestFieldValueDescrDual
{
  public ItestFieldValueDescrDualObject? As_FieldValueDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrDualObject
  : GqlpModelBase
  , ItestFieldValueDescrDualObject
{
  public testEnumFieldValueDescrDual Field { get; set; }

  public testFieldValueDescrDualObject
    ( testEnumFieldValueDescrDual pfield
    )
  {
    Field = pfield;
  }
}
