//HintName: test_field-object+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-object+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldObjDual
  : GqlpModelBase
  , ItestFieldObjDual
{
  public ItestFieldObjDualObject? As_FieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldObjDualObject
  : GqlpModelBase
  , ItestFieldObjDualObject
{
  public ItestFldFieldObjDual Field { get; set; }

  public testFieldObjDualObject
    ( ItestFldFieldObjDual pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldObjDual
  : GqlpModelBase
  , ItestFldFieldObjDual
{
  public string? AsString { get; set; }
  public ItestFldFieldObjDualObject? As_FldFieldObjDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldObjDualObject
  : GqlpModelBase
  , ItestFldFieldObjDualObject
{
  public decimal Field { get; set; }

  public testFldFieldObjDualObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
