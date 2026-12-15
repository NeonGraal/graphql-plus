//HintName: test_generic-parent-enum-dom+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-dom+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_dom_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomOutp
  : testFieldGnrcPrntEnumDomOutp<ItestDomGnrcPrntEnumDomOutp>
  , ItestGnrcPrntEnumDomOutp
{
  public ItestGnrcPrntEnumDomOutpObject? As_GnrcPrntEnumDomOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumDomOutpObject
  : testFieldGnrcPrntEnumDomOutpObject<ItestDomGnrcPrntEnumDomOutp>
  , ItestGnrcPrntEnumDomOutpObject
{

  public testGnrcPrntEnumDomOutpObject
    ( ItestDomGnrcPrntEnumDomOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomOutp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomOutp<TRef>
{
  public ItestFieldGnrcPrntEnumDomOutpObject<TRef>? As_FieldGnrcPrntEnumDomOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumDomOutpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumDomOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumDomOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomGnrcPrntEnumDomOutp
  : GqlpDomainEnum
  , ItestDomGnrcPrntEnumDomOutp
{
  public new testEnumGnrcPrntEnumDomOutp? Value { get; set; }
}
