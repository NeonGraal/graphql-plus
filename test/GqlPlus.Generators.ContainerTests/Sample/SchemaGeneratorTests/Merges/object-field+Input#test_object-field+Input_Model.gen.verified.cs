//HintName: test_object-field+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldInp
  : GqlpModelBase
  , ItestObjFieldInp
{
  public ItestObjFieldInpObject? As_ObjFieldInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldInpObject
  : GqlpModelBase
  , ItestObjFieldInpObject
{
  public ItestFldObjFieldInp Field { get; set; }

  public testObjFieldInpObject
    ( ItestFldObjFieldInp pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldObjFieldInp
  : GqlpModelBase
  , ItestFldObjFieldInp
{
  public ItestFldObjFieldInpObject? As_FldObjFieldInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldObjFieldInpObject
  : GqlpModelBase
  , ItestFldObjFieldInpObject
{

  public testFldObjFieldInpObject
    ()
  {
  }
}
