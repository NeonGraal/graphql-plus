//HintName: test_input-field-String_Model.gen.cs
// Generated from {CurrentDirectory}input-field-String.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_String;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInpFieldStr
  : GqlpModelBase
  , ItestInpFieldStr
{
  public ItestInpFieldStrObject? As_InpFieldStr { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInpFieldStrObject
  : GqlpModelBase
  , ItestInpFieldStrObject
{
  public string Field { get; set; }

  public testInpFieldStrObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
