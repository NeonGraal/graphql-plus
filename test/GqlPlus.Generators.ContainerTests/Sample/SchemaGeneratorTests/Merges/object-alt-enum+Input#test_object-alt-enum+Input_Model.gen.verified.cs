//HintName: test_object-alt-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltEnumInp
  : GqlpModelBase
  , ItestObjAltEnumInp
{
  public bool? AsBooleantrue { get; set; }
  public bool? AsBooleanfalse { get; set; }
  public ItestObjAltEnumInpObject? As_ObjAltEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltEnumInpObject
  : GqlpModelBase
  , ItestObjAltEnumInpObject
{

  public testObjAltEnumInpObject
    ()
  {
  }
}
