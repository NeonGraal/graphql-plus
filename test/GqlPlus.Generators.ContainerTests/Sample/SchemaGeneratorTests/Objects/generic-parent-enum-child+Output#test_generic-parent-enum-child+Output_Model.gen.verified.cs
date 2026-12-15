//HintName: test_generic-parent-enum-child+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-child+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_child_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildOutp
  : testFieldGnrcPrntEnumChildOutp<testParentGnrcPrntEnumChildOutp>
  , ItestGnrcPrntEnumChildOutp
{
  public ItestGnrcPrntEnumChildOutpObject? As_GnrcPrntEnumChildOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntEnumChildOutpObject
  : testFieldGnrcPrntEnumChildOutpObject<testParentGnrcPrntEnumChildOutp>
  , ItestGnrcPrntEnumChildOutpObject
{

  public testGnrcPrntEnumChildOutpObject
    ( testParentGnrcPrntEnumChildOutp pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildOutp<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildOutp<TRef>
{
  public ItestFieldGnrcPrntEnumChildOutpObject<TRef>? As_FieldGnrcPrntEnumChildOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldGnrcPrntEnumChildOutpObject<TRef>
  : GqlpModelBase
  , ItestFieldGnrcPrntEnumChildOutpObject<TRef>
{
  public TRef Field { get; set; }

  public testFieldGnrcPrntEnumChildOutpObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}
