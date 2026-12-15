//HintName: test_generic-parent-enum-child+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-child+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_child_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildDual
  : testFieldGnrcPrntEnumChildDual<testParentGnrcPrntEnumChildDual>
  , ItestGnrcPrntEnumChildDual
{
  public ItestGnrcPrntEnumChildDualObject? As_GnrcPrntEnumChildDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildDualObject
  : testFieldGnrcPrntEnumChildDualObject<testParentGnrcPrntEnumChildDual>
  , ItestGnrcPrntEnumChildDualObject
{

  public testGnrcPrntEnumChildDualObject
    ( testParentGnrcPrntEnumChildDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildDual<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildDual<TRef>
{
  public ItestFieldGnrcPrntEnumChildDualObject<TRef>? As_FieldGnrcPrntEnumChildDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildDualObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildDualObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumChildDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
