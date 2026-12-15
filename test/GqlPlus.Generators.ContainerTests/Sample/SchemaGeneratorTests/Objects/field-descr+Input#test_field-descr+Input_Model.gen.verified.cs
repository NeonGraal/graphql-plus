//HintName: test_field-descr+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldDescrInp
  : GqlpModelBase
  , ItestFieldDescrInp
{
  public ItestFieldDescrInpObject? As_FieldDescrInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldDescrInpObject
  : GqlpModelBase
  , ItestFieldDescrInpObject
{
  public string Field { get; set; }

  public testFieldDescrInpObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
