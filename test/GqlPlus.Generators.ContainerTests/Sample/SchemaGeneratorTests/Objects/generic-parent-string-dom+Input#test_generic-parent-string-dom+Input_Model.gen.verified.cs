//HintName: test_generic-parent-string-dom+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-string-dom+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_string_dom_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomInp
  : testFieldGnrcPrntStrDomInp<ItestDomGnrcPrntStrDomInp>
  , ItestGnrcPrntStrDomInp
{
  public ItestGnrcPrntStrDomInpObject? As_GnrcPrntStrDomInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomInpObject
  : testFieldGnrcPrntStrDomInpObject<ItestDomGnrcPrntStrDomInp>
  , ItestGnrcPrntStrDomInpObject
{

  public testGnrcPrntStrDomInpObject
    ( ItestDomGnrcPrntStrDomInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomInp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomInp<TRef>
{
  public ItestFieldGnrcPrntStrDomInpObject<TRef>? As_FieldGnrcPrntStrDomInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomInpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomInpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntStrDomInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntStrDomInp
  : GqlpDomainString
  , ItestDomGnrcPrntStrDomInp
{
}
