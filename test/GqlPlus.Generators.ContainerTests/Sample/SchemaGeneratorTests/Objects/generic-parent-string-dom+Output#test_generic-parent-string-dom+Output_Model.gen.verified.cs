//HintName: test_generic-parent-string-dom+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-string-dom+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_string_dom_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomOutp
  : testFieldGnrcPrntStrDomOutp<ItestDomGnrcPrntStrDomOutp>
  , ItestGnrcPrntStrDomOutp
{
  public ItestGnrcPrntStrDomOutpObject? As_GnrcPrntStrDomOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntStrDomOutpObject
  : testFieldGnrcPrntStrDomOutpObject<ItestDomGnrcPrntStrDomOutp>
  , ItestGnrcPrntStrDomOutpObject
{

  public testGnrcPrntStrDomOutpObject
    ( ItestDomGnrcPrntStrDomOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomOutp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomOutp<TRef>
{
  public ItestFieldGnrcPrntStrDomOutpObject<TRef>? As_FieldGnrcPrntStrDomOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntStrDomOutpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntStrDomOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntStrDomOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntStrDomOutp
  : GqlpDomainString
  , ItestDomGnrcPrntStrDomOutp
{
}
