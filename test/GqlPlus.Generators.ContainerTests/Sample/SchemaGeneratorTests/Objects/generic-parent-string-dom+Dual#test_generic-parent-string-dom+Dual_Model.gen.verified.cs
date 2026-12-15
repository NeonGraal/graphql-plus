//HintName: test_generic-parent-string-dom+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-string-dom+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_string_dom_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomDual
  : testFieldGnrcPrntStrDomDual<ItestDomGnrcPrntStrDomDual>
  , ItestGnrcPrntStrDomDual
{
  public ItestGnrcPrntStrDomDualObject? As_GnrcPrntStrDomDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomDualObject
  : testFieldGnrcPrntStrDomDualObject<ItestDomGnrcPrntStrDomDual>
  , ItestGnrcPrntStrDomDualObject
{

  public testGnrcPrntStrDomDualObject
    ( ItestDomGnrcPrntStrDomDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomDual<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomDual<TRef>
{
  public ItestFieldGnrcPrntStrDomDualObject<TRef>? As_FieldGnrcPrntStrDomDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomDualObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomDualObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntStrDomDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntStrDomDual
  : GqlpDomainString
  , ItestDomGnrcPrntStrDomDual
{
}
