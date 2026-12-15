//HintName: test_constraint-enum-parent+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumPrntDual
  : GqlpModelBase
  , ItestCnstEnumPrntDual
{
  public ItestRefCnstEnumPrntDual<testEnumCnstEnumPrntDual>? AsEnumCnstEnumPrntDualcnstEnumPrntDual { get; set; }
  public ItestCnstEnumPrntDualObject? As_CnstEnumPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumPrntDualObject
  : GqlpModelBase
  , ItestCnstEnumPrntDualObject
{

  public testCnstEnumPrntDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumPrntDual<TType>
  : GqlpModelBase
  , ItestRefCnstEnumPrntDual<TType>
{
  public ItestRefCnstEnumPrntDualObject<TType>? As_RefCnstEnumPrntDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumPrntDualObject<TType>
  : GqlpModelBase
  , ItestRefCnstEnumPrntDualObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstEnumPrntDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
