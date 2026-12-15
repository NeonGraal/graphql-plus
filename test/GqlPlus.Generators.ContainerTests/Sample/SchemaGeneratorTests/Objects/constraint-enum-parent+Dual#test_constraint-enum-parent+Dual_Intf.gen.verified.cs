//HintName: test_constraint-enum-parent+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstEnumPrntDual
  : IGqlpInterfaceBase
{
  ItestRefCnstEnumPrntDual<testEnumCnstEnumPrntDual>? AsEnumCnstEnumPrntDualcnstEnumPrntDual { get; }
  ItestCnstEnumPrntDualObject? As_CnstEnumPrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstEnumPrntDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstEnumPrntDual<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstEnumPrntDualObject<TType>? As_RefCnstEnumPrntDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstEnumPrntDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumCnstEnumPrntDual
{
  parentCnstEnumPrntDual = testParentCnstEnumPrntDual.parentCnstEnumPrntDual,
  cnstEnumPrntDual,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testParentCnstEnumPrntDual
{
  parentCnstEnumPrntDual,
}
