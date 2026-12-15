//HintName: test_generic-parent-simple-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-simple-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_simple_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumInp
  : testFieldGnrcPrntSmplEnumInp<testEnumGnrcPrntSmplEnumInp>
  , ItestGnrcPrntSmplEnumInp
{
  public ItestGnrcPrntSmplEnumInpObject? As_GnrcPrntSmplEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntSmplEnumInpObject
  : testFieldGnrcPrntSmplEnumInpObject<testEnumGnrcPrntSmplEnumInp>
  , ItestGnrcPrntSmplEnumInpObject
{

  public testGnrcPrntSmplEnumInpObject
    ( testEnumGnrcPrntSmplEnumInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumInp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumInp<TRef>
{
  public ItestFieldGnrcPrntSmplEnumInpObject<TRef>? As_FieldGnrcPrntSmplEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntSmplEnumInpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntSmplEnumInpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntSmplEnumInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
