//HintName: test_object-alt-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltEnumOutp
  : GqlpModelBase
  , ItestObjAltEnumOutp
{
  public bool? AsBooleantrue { get; set; }
  public bool? AsBooleanfalse { get; set; }
  public ItestObjAltEnumOutpObject? As_ObjAltEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltEnumOutpObject
  : GqlpModelBase
  , ItestObjAltEnumOutpObject
{

  public testObjAltEnumOutpObject
    ()
  {
  }
}
