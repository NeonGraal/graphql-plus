//HintName: test_field-simple+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-simple+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldSmplOutp
  : GqlpModelBase
  , ItestFieldSmplOutp
{
  public ItestFieldSmplOutpObject? As_FieldSmplOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldSmplOutpObject
  : GqlpModelBase
  , ItestFieldSmplOutpObject
{
  public decimal Field { get; set; }

  public testFieldSmplOutpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
