//HintName: test_generic-parent-enum-dom+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-dom+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_dom_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomDual
  : testFieldGnrcPrntEnumDomDual<ItestDomGnrcPrntEnumDomDual>
  , ItestGnrcPrntEnumDomDual
{
  public ItestGnrcPrntEnumDomDualObject? As_GnrcPrntEnumDomDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomDualObject
  : testFieldGnrcPrntEnumDomDualObject<ItestDomGnrcPrntEnumDomDual>
  , ItestGnrcPrntEnumDomDualObject
{

  public testGnrcPrntEnumDomDualObject
    ( ItestDomGnrcPrntEnumDomDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomDual<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomDual<TRef>
{
  public ItestFieldGnrcPrntEnumDomDualObject<TRef>? As_FieldGnrcPrntEnumDomDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomDualObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomDualObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumDomDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntEnumDomDual
  : GqlpDomainEnum
  , ItestDomGnrcPrntEnumDomDual
{
  public new testEnumGnrcPrntEnumDomDual? Value { get; set; }
}
