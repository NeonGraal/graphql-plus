//HintName: test_object-field-type-alias+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldTypeAliasInp
  : GqlpModelBase
  , ItestObjFieldTypeAliasInp
{
  public ItestObjFieldTypeAliasInpObject? As_ObjFieldTypeAliasInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldTypeAliasInpObject
  : GqlpModelBase
  , ItestObjFieldTypeAliasInpObject
{
  public string Field { get; set; }

  public testObjFieldTypeAliasInpObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
