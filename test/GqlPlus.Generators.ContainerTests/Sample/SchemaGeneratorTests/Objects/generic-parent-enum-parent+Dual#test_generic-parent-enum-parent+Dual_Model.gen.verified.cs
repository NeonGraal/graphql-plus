//HintName: test_generic-parent-enum-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumPrntDual
  : testFieldGnrcPrntEnumPrntDual<testEnumGnrcPrntEnumPrntDual>
  , ItestGnrcPrntEnumPrntDual
{
  public ItestGnrcPrntEnumPrntDualObject? As_GnrcPrntEnumPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumPrntDualObject
  : testFieldGnrcPrntEnumPrntDualObject<testEnumGnrcPrntEnumPrntDual>
  , ItestGnrcPrntEnumPrntDualObject
{

  public testGnrcPrntEnumPrntDualObject
    ( testEnumGnrcPrntEnumPrntDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumPrntDual<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumPrntDual<TRef>
{
  public ItestFieldGnrcPrntEnumPrntDualObject<TRef>? As_FieldGnrcPrntEnumPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumPrntDualObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumPrntDualObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumPrntDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
