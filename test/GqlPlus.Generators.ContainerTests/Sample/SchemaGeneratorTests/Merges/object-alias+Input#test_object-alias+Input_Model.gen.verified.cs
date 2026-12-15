//HintName: test_object-alias+Input_Model.gen.cs
// Generated from {CurrentDirectory}object-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAliasInp
  : GqlpModelBase
  , ItestObjAliasInp
{
  public ItestObjAliasInpObject? As_ObjAliasInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAliasInpObject
  : GqlpModelBase
  , ItestObjAliasInpObject
{

  public testObjAliasInpObject
    ()
  {
  }
}
