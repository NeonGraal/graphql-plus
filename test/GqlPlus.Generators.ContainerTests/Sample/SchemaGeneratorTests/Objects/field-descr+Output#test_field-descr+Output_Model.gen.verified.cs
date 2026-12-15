//HintName: test_field-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDescrOutp
  : GqlpModelBase
  , ItestFieldDescrOutp
{
  public ItestFieldDescrOutpObject? As_FieldDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDescrOutpObject
  : GqlpModelBase
  , ItestFieldDescrOutpObject
{
  public string Field { get; set; }

  public testFieldDescrOutpObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
