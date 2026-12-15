//HintName: test_field+Output_Model.gen.cs
// Generated from {CurrentDirectory}field+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldOutp
  : GqlpModelBase
  , ItestFieldOutp
{
  public ItestFieldOutpObject? As_FieldOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldOutpObject
  : GqlpModelBase
  , ItestFieldOutpObject
{
  public string Field { get; set; }

  public testFieldOutpObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
