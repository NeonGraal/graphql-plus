//HintName: test_field-object+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-object+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldObjInp
  : GqlpModelBase
  , ItestFieldObjInp
{
  public ItestFieldObjInpObject? As_FieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldObjInpObject
  : GqlpModelBase
  , ItestFieldObjInpObject
{
  public ItestFldFieldObjInp Field { get; set; }

  public testFieldObjInpObject
    ( ItestFldFieldObjInp pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldObjInp
  : GqlpModelBase
  , ItestFldFieldObjInp
{
  public string? AsString { get; set; }
  public ItestFldFieldObjInpObject? As_FldFieldObjInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldObjInpObject
  : GqlpModelBase
  , ItestFldFieldObjInpObject
{
  public decimal Field { get; set; }

  public testFldFieldObjInpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
