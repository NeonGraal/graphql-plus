//HintName: test_field-value+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-value+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldValueOutp
  : GqlpModelBase
  , ItestFieldValueOutp
{
  public ItestFieldValueOutpObject? As_FieldValueOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldValueOutpObject
  : GqlpModelBase
  , ItestFieldValueOutpObject
{
  public testEnumFieldValueOutp Field { get; set; }

  public testFieldValueOutpObject
    ( testEnumFieldValueOutp pfield
    )
  {
    Field = pfield;
  }
}
