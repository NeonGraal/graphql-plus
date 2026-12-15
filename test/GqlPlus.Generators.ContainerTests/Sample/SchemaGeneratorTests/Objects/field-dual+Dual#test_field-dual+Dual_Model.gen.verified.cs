//HintName: test_field-dual+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDualDual
  : GqlpModelBase
  , ItestFieldDualDual
{
  public ItestFieldDualDualObject? As_FieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDualDualObject
  : GqlpModelBase
  , ItestFieldDualDualObject
{
  public ItestFldFieldDualDual Field { get; set; }

  public testFieldDualDualObject
    ( ItestFldFieldDualDual pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldDualDual
  : GqlpModelBase
  , ItestFldFieldDualDual
{
  public string? AsString { get; set; }
  public ItestFldFieldDualDualObject? As_FldFieldDualDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldDualDualObject
  : GqlpModelBase
  , ItestFldFieldDualDualObject
{
  public decimal Field { get; set; }

  public testFldFieldDualDualObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
