//HintName: test_object-field-alias+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldAliasOutp
  : GqlpModelBase
  , ItestObjFieldAliasOutp
{
  public ItestObjFieldAliasOutpObject? As_ObjFieldAliasOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjFieldAliasOutpObject
  : GqlpModelBase
  , ItestObjFieldAliasOutpObject
{
  public ItestFldObjFieldAliasOutp Field { get; set; }

  public testObjFieldAliasOutpObject
    ( ItestFldObjFieldAliasOutp pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldObjFieldAliasOutp
  : GqlpModelBase
  , ItestFldObjFieldAliasOutp
{
  public ItestFldObjFieldAliasOutpObject? As_FldObjFieldAliasOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldObjFieldAliasOutpObject
  : GqlpModelBase
  , ItestFldObjFieldAliasOutpObject
{

  public testFldObjFieldAliasOutpObject
    ()
  {
  }
}
