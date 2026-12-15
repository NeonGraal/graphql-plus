//HintName: test_field+Input_Model.gen.cs
// Generated from {CurrentDirectory}field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldInp
  : GqlpModelBase
  , ItestFieldInp
{
  public ItestFieldInpObject? As_FieldInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldInpObject
  : GqlpModelBase
  , ItestFieldInpObject
{
  public string Field { get; set; }

  public testFieldInpObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
