//HintName: test_object-field-enum-alias+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-field-enum-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldEnumAliasInp
  : GqlpModelBase
  , ItestObjFieldEnumAliasInp
{
  public ItestObjFieldEnumAliasInpObject? As_ObjFieldEnumAliasInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldEnumAliasInpObject
  : GqlpModelBase
  , ItestObjFieldEnumAliasInpObject
{
  public bool Field { get; set; }

  public testObjFieldEnumAliasInpObject
    ( bool pfield
    )
  {
    Field = pfield;
  }
}
