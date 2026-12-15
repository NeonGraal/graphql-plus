//HintName: test_constraint-parent-enum+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumDual
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumDual<testParentCnstPrntEnumDual>? AsParentCnstPrntEnumDualparentCnstPrntEnumDual { get; }
  ItestCnstPrntEnumDualObject? As_CnstPrntEnumDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumDual<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumDualObject<TType>? As_RefCnstPrntEnumDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumCnstPrntEnumDual
{
  parentCnstPrntEnumDual = testParentCnstPrntEnumDual.parentCnstPrntEnumDual,
  cnstPrntEnumDual,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testParentCnstPrntEnumDual
{
  parentCnstPrntEnumDual,
}
