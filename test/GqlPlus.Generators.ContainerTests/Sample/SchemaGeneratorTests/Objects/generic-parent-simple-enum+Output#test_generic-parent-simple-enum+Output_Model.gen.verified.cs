//HintName: test_generic-parent-simple-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-simple-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_simple_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumOutp
  : testFieldGnrcPrntSmplEnumOutp<testEnumGnrcPrntSmplEnumOutp>
  , ItestGnrcPrntSmplEnumOutp
{
  public ItestGnrcPrntSmplEnumOutpObject? As_GnrcPrntSmplEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumOutpObject
  : testFieldGnrcPrntSmplEnumOutpObject<testEnumGnrcPrntSmplEnumOutp>
  , ItestGnrcPrntSmplEnumOutpObject
{

  public testGnrcPrntSmplEnumOutpObject
    ( testEnumGnrcPrntSmplEnumOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumOutp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumOutp<TRef>
{
  public ItestFieldGnrcPrntSmplEnumOutpObject<TRef>? As_FieldGnrcPrntSmplEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumOutpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntSmplEnumOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
