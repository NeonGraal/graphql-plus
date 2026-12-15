//HintName: test_field-simple+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldSmplDual
  : GqlpModelBase
  , ItestFieldSmplDual
{
  public ItestFieldSmplDualObject? As_FieldSmplDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldSmplDualObject
  : GqlpModelBase
  , ItestFieldSmplDualObject
{
  public decimal Field { get; set; }

  public testFieldSmplDualObject
    ( decimal pfield
    )
  {
    Field = pfield;
  }
}
