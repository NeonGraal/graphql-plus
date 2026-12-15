//HintName: test_field+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDual
  : GqlpModelBase
  , ItestFieldDual
{
  public ItestFieldDualObject? As_FieldDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldDualObject
  : GqlpModelBase
  , ItestFieldDualObject
{
  public string Field { get; set; }

  public testFieldDualObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
