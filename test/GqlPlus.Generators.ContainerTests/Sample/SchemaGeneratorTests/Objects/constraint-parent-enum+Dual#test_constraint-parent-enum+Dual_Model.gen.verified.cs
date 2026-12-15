//HintName: test_constraint-parent-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstPrntEnumDual
  : GqlpModelBase
  , ItestCnstPrntEnumDual
{
  public ItestRefCnstPrntEnumDual<testParentCnstPrntEnumDual>? AsParentCnstPrntEnumDualparentCnstPrntEnumDual { get; set; }
  public ItestCnstPrntEnumDualObject? As_CnstPrntEnumDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstPrntEnumDualObject
  : GqlpModelBase
  , ItestCnstPrntEnumDualObject
{

  public testCnstPrntEnumDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstPrntEnumDual<TType>
  : GqlpModelBase
  , ItestRefCnstPrntEnumDual<TType>
{
  public ItestRefCnstPrntEnumDualObject<TType>? As_RefCnstPrntEnumDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstPrntEnumDualObject<TType>
  : GqlpModelBase
  , ItestRefCnstPrntEnumDualObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstPrntEnumDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
