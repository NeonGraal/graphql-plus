//HintName: test_generic-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcEnumDual
  : GqlpModelBase
  , ItestGnrcEnumDual
{
  public ItestRefGnrcEnumDual<testEnumGnrcEnumDual>? AsEnumGnrcEnumDualgnrcEnumDual { get; set; }
  public ItestGnrcEnumDualObject? As_GnrcEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcEnumDualObject
  : GqlpModelBase
  , ItestGnrcEnumDualObject
{

  public testGnrcEnumDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcEnumDual<TType>
  : GqlpModelBase
  , ItestRefGnrcEnumDual<TType>
{
  public ItestRefGnrcEnumDualObject<TType>? As_RefGnrcEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcEnumDualObject<TType>
  : GqlpModelBase
  , ItestRefGnrcEnumDualObject<TType>
{
  public TType Field { get; set; }

  public testRefGnrcEnumDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
