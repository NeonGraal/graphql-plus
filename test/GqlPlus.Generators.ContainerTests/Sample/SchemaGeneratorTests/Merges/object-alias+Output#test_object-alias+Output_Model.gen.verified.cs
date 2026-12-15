//HintName: test_object-alias+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-alias+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAliasOutp
  : GqlpModelBase
  , ItestObjAliasOutp
{
  public ItestObjAliasOutpObject? As_ObjAliasOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAliasOutpObject
  : GqlpModelBase
  , ItestObjAliasOutpObject
{

  public testObjAliasOutpObject
    ()
  {
  }
}
