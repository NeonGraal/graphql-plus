//HintName: test_generic-parent-enum-parent+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_parent_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntEnumPrntDual
  : ItestFieldGnrcPrntEnumPrntDual<testEnumGnrcPrntEnumPrntDual>
{
  ItestGnrcPrntEnumPrntDualObject? As_GnrcPrntEnumPrntDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntEnumPrntDualObject
  : ItestFieldGnrcPrntEnumPrntDualObject<testEnumGnrcPrntEnumPrntDual>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldGnrcPrntEnumPrntDual<TRef>
  : IGqlpInterfaceBase
{
  ItestFieldGnrcPrntEnumPrntDualObject<TRef>? As_FieldGnrcPrntEnumPrntDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldGnrcPrntEnumPrntDualObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumGnrcPrntEnumPrntDual
{
  gnrcPrntEnumPrntDualParent = testParentGnrcPrntEnumPrntDual.gnrcPrntEnumPrntDualParent,
  gnrcPrntEnumPrntDualLabel,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testParentGnrcPrntEnumPrntDual
{
  gnrcPrntEnumPrntDualParent,
}
