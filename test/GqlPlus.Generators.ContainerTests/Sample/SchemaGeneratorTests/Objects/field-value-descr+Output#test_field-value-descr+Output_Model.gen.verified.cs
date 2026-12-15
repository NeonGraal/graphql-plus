//HintName: test_field-value-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrOutp
  : GqlpModelBase
  , ItestFieldValueDescrOutp
{
  public ItestFieldValueDescrOutpObject? As_FieldValueDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldValueDescrOutpObject
  : GqlpModelBase
  , ItestFieldValueDescrOutpObject
{
  public testEnumFieldValueDescrOutp Field { get; set; }

  public testFieldValueDescrOutpObject
    ( testEnumFieldValueDescrOutp pfield
    )
  {
    Field = pfield;
  }
}
