//HintName: test_generic-parent-enum-child+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-child+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_child_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildInp
  : testFieldGnrcPrntEnumChildInp<testParentGnrcPrntEnumChildInp>
  , ItestGnrcPrntEnumChildInp
{
  public ItestGnrcPrntEnumChildInpObject? As_GnrcPrntEnumChildInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildInpObject
  : testFieldGnrcPrntEnumChildInpObject<testParentGnrcPrntEnumChildInp>
  , ItestGnrcPrntEnumChildInpObject
{

  public testGnrcPrntEnumChildInpObject
    ( testParentGnrcPrntEnumChildInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildInp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildInp<TRef>
{
  public ItestFieldGnrcPrntEnumChildInpObject<TRef>? As_FieldGnrcPrntEnumChildInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildInpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildInpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumChildInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
