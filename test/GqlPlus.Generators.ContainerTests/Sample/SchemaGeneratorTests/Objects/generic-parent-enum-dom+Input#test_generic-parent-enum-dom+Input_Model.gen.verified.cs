//HintName: test_generic-parent-enum-dom+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-dom+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_dom_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomInp
  : testFieldGnrcPrntEnumDomInp<ItestDomGnrcPrntEnumDomInp>
  , ItestGnrcPrntEnumDomInp
{
  public ItestGnrcPrntEnumDomInpObject? As_GnrcPrntEnumDomInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomInpObject
  : testFieldGnrcPrntEnumDomInpObject<ItestDomGnrcPrntEnumDomInp>
  , ItestGnrcPrntEnumDomInpObject
{

  public testGnrcPrntEnumDomInpObject
    ( ItestDomGnrcPrntEnumDomInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomInp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomInp<TRef>
{
  public ItestFieldGnrcPrntEnumDomInpObject<TRef>? As_FieldGnrcPrntEnumDomInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomInpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomInpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumDomInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntEnumDomInp
  : GqlpDomainEnum
  , ItestDomGnrcPrntEnumDomInp
{
  public new testEnumGnrcPrntEnumDomInp? Value { get; set; }
}
