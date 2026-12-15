//HintName: test_object-field-alias+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldAliasInp
  : GqlpModelBase
  , ItestObjFieldAliasInp
{
  public ItestObjFieldAliasInpObject? As_ObjFieldAliasInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldAliasInpObject
  : GqlpModelBase
  , ItestObjFieldAliasInpObject
{
  public ItestFldObjFieldAliasInp Field { get; set; }

  public testObjFieldAliasInpObject
    ( ItestFldObjFieldAliasInp pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldAliasInp
  : GqlpModelBase
  , ItestFldObjFieldAliasInp
{
  public ItestFldObjFieldAliasInpObject? As_FldObjFieldAliasInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldAliasInpObject
  : GqlpModelBase
  , ItestFldObjFieldAliasInpObject
{

  public testFldObjFieldAliasInpObject
    ()
  {
  }
}
