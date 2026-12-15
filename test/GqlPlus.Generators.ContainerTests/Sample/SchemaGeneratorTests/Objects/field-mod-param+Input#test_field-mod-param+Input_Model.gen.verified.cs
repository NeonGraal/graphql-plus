//HintName: test_field-mod-param+Input_Model.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModParamInp<TMod>
  : GqlpModelBase
  , ItestFieldModParamInp<TMod>
{
  public ItestFieldModParamInpObject<TMod>? As_FieldModParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModParamInpObject<TMod>
  : GqlpModelBase
  , ItestFieldModParamInpObject<TMod>
{
  public IDictionary<TMod, ItestFldFieldModParamInp> Field { get; set; }

  public testFieldModParamInpObject
    ( IDictionary<TMod, ItestFldFieldModParamInp> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldModParamInp
  : GqlpModelBase
  , ItestFldFieldModParamInp
{
  public string? AsString { get; set; }
  public ItestFldFieldModParamInpObject? As_FldFieldModParamInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldModParamInpObject
  : GqlpModelBase
  , ItestFldFieldModParamInpObject
{
  public decimal Field { get; set; }

  public testFldFieldModParamInpObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
