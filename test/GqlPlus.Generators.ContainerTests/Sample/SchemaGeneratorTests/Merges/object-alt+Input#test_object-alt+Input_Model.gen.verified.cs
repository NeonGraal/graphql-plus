//HintName: test_object-alt+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltInp
  : GqlpModelBase
  , ItestObjAltInp
{
  public ItestObjAltInpType? AsObjAltInpType { get; set; }
  public ItestObjAltInpObject? As_ObjAltInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltInpObject
  : GqlpModelBase
  , ItestObjAltInpObject
{

  public testObjAltInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltInpType
  : GqlpModelBase
  , ItestObjAltInpType
{
  public ItestObjAltInpTypeObject? As_ObjAltInpType { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltInpTypeObject
  : GqlpModelBase
  , ItestObjAltInpTypeObject
{

  public testObjAltInpTypeObject
    ()
  {
  }
}
