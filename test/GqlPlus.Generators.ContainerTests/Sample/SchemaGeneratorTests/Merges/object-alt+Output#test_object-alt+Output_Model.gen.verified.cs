//HintName: test_object-alt+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltOutp
  : GqlpModelBase
  , ItestObjAltOutp
{
  public ItestObjAltOutpType? AsObjAltOutpType { get; set; }
  public ItestObjAltOutpObject? As_ObjAltOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltOutpObject
  : GqlpModelBase
  , ItestObjAltOutpObject
{

  public testObjAltOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltOutpType
  : GqlpModelBase
  , ItestObjAltOutpType
{
  public ItestObjAltOutpTypeObject? As_ObjAltOutpType { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjAltOutpTypeObject
  : GqlpModelBase
  , ItestObjAltOutpTypeObject
{

  public testObjAltOutpTypeObject
    ()
  {
  }
}
