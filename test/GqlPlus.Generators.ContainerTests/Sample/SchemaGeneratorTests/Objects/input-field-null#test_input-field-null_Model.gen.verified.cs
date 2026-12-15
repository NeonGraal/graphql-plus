//HintName: test_input-field-null_Model.gen.cs
// Generated from {CurrentDirectory}input-field-null.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_null;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldNull
  : GqlpModelBase
  , ItestInpFieldNull
{
  public ItestInpFieldNullObject? As_InpFieldNull { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInpFieldNullObject
  : GqlpModelBase
  , ItestInpFieldNullObject
{
  public ItestFldInpFieldNull? Field { get; set; }

  public testInpFieldNullObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldInpFieldNull
  : GqlpModelBase
  , ItestFldInpFieldNull
{
  public ItestFldInpFieldNullObject? As_FldInpFieldNull { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldInpFieldNullObject
  : GqlpModelBase
  , ItestFldInpFieldNullObject
{

  public testFldInpFieldNullObject
    ()
  {
  }
}
