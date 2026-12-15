//HintName: test_field-simple+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldSmplInp
  : GqlpModelBase
  , ItestFieldSmplInp
{
  public ItestFieldSmplInpObject? As_FieldSmplInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldSmplInpObject
  : GqlpModelBase
  , ItestFieldSmplInpObject
{
  public decimal Field { get; set; }

  public testFieldSmplInpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
