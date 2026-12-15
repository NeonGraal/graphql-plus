//HintName: test_field-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDualOutp
  : GqlpModelBase
  , ItestFieldDualOutp
{
  public ItestFieldDualOutpObject? As_FieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDualOutpObject
  : GqlpModelBase
  , ItestFieldDualOutpObject
{
  public ItestFldFieldDualOutp Field { get; set; }

  public testFieldDualOutpObject
    ( ItestFldFieldDualOutp pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldDualOutp
  : GqlpModelBase
  , ItestFldFieldDualOutp
{
  public string? AsString { get; set; }
  public ItestFldFieldDualOutpObject? As_FldFieldDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldDualOutpObject
  : GqlpModelBase
  , ItestFldFieldDualOutpObject
{
  public decimal Field { get; set; }

  public testFldFieldDualOutpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
