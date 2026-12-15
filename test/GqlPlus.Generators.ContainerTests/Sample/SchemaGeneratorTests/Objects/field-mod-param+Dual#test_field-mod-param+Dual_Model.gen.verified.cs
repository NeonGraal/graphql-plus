//HintName: test_field-mod-param+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModParamDual<TMod>
  : GqlpModelBase
  , ItestFieldModParamDual<TMod>
{
  public ItestFieldModParamDualObject<TMod>? As_FieldModParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldModParamDualObject<TMod>
  : GqlpModelBase
  , ItestFieldModParamDualObject<TMod>
{
  public IDictionary<TMod, ItestFldFieldModParamDual> Field { get; set; }

  public testFieldModParamDualObject
    ( IDictionary<TMod, ItestFldFieldModParamDual> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldModParamDual
  : GqlpModelBase
  , ItestFldFieldModParamDual
{
  public string? AsString { get; set; }
  public ItestFldFieldModParamDualObject? As_FldFieldModParamDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldFieldModParamDualObject
  : GqlpModelBase
  , ItestFldFieldModParamDualObject
{
  public decimal Field { get; set; }

  public testFldFieldModParamDualObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
