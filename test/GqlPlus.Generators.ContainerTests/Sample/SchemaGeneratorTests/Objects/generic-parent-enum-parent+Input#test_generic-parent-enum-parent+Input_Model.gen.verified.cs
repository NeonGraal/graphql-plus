//HintName: test_generic-parent-enum-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumPrntInp
  : testFieldGnrcPrntEnumPrntInp<testEnumGnrcPrntEnumPrntInp>
  , ItestGnrcPrntEnumPrntInp
{
  public ItestGnrcPrntEnumPrntInpObject? As_GnrcPrntEnumPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumPrntInpObject
  : testFieldGnrcPrntEnumPrntInpObject<testEnumGnrcPrntEnumPrntInp>
  , ItestGnrcPrntEnumPrntInpObject
{

  public testGnrcPrntEnumPrntInpObject
    ( testEnumGnrcPrntEnumPrntInp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumPrntInp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumPrntInp<TRef>
{
  public ItestFieldGnrcPrntEnumPrntInpObject<TRef>? As_FieldGnrcPrntEnumPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumPrntInpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumPrntInpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumPrntInpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
