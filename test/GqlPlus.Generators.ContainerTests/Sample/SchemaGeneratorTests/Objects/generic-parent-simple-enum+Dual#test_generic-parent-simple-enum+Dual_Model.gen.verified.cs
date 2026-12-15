//HintName: test_generic-parent-simple-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-simple-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_simple_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumDual
  : testFieldGnrcPrntSmplEnumDual<testEnumGnrcPrntSmplEnumDual>
  , ItestGnrcPrntSmplEnumDual
{
  public ItestGnrcPrntSmplEnumDualObject? As_GnrcPrntSmplEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumDualObject
  : testFieldGnrcPrntSmplEnumDualObject<testEnumGnrcPrntSmplEnumDual>
  , ItestGnrcPrntSmplEnumDualObject
{

  public testGnrcPrntSmplEnumDualObject
    ( testEnumGnrcPrntSmplEnumDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumDual<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumDual<TRef>
{
  public ItestFieldGnrcPrntSmplEnumDualObject<TRef>? As_FieldGnrcPrntSmplEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumDualObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumDualObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntSmplEnumDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
