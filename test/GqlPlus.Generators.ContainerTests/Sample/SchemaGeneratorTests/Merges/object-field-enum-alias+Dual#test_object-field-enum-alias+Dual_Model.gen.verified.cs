//HintName: test_object-field-enum-alias+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-field-enum-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldEnumAliasDual
  : GqlpModelBase
  , ItestObjFieldEnumAliasDual
{
  public ItestObjFieldEnumAliasDualObject? As_ObjFieldEnumAliasDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldEnumAliasDualObject
  : GqlpModelBase
  , ItestObjFieldEnumAliasDualObject
{
  public bool Field { get; set; }

  public testObjFieldEnumAliasDualObject
    ( bool pfield
    )
  {
    Field = pfield;
  }
}
