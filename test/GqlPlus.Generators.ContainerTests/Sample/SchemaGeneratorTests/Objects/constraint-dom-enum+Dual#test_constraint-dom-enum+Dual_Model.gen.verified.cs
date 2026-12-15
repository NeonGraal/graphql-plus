//HintName: test_constraint-dom-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumDual
  : GqlpModelBase
  , ItestCnstDomEnumDual
{
  public ItestRefCnstDomEnumDual<testEnumCnstDomEnumDual>? AsEnumCnstDomEnumDualcnstDomEnumDual { get; set; }
  public ItestCnstDomEnumDualObject? As_CnstDomEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumDualObject
  : GqlpModelBase
  , ItestCnstDomEnumDualObject
{

  public testCnstDomEnumDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumDual<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumDual<TType>
{
  public ItestRefCnstDomEnumDualObject<TType>? As_RefCnstDomEnumDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumDualObject<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumDualObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstDomEnumDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testJustCnstDomEnumDual
  : GqlpDomainEnum
  , ItestJustCnstDomEnumDual
{
  public new testEnumCnstDomEnumDual? Value { get; set; }
}
