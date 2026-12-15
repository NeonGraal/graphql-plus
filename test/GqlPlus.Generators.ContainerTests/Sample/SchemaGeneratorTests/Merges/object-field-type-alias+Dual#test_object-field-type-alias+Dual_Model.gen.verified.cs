//HintName: test_object-field-type-alias+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldTypeAliasDual
  : GqlpModelBase
  , ItestObjFieldTypeAliasDual
{
  public ItestObjFieldTypeAliasDualObject? As_ObjFieldTypeAliasDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldTypeAliasDualObject
  : GqlpModelBase
  , ItestObjFieldTypeAliasDualObject
{
  public string Field { get; set; }

  public testObjFieldTypeAliasDualObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
