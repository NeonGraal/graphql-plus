//HintName: test_generic-parent-enum-parent+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntEnumPrntOutp
  : ItestFieldGnrcPrntEnumPrntOutp<testEnumGnrcPrntEnumPrntOutp>
{
  ItestGnrcPrntEnumPrntOutpObject? As_GnrcPrntEnumPrntOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntEnumPrntOutpObject
  : ItestFieldGnrcPrntEnumPrntOutpObject<testEnumGnrcPrntEnumPrntOutp>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldGnrcPrntEnumPrntOutp<TRef>
  : IGqlpInterfaceBase
{
  ItestFieldGnrcPrntEnumPrntOutpObject<TRef>? As_FieldGnrcPrntEnumPrntOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldGnrcPrntEnumPrntOutpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumGnrcPrntEnumPrntOutp
{
  gnrcPrntEnumPrntOutpParent = testParentGnrcPrntEnumPrntOutp.gnrcPrntEnumPrntOutpParent,
  gnrcPrntEnumPrntOutpLabel,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testParentGnrcPrntEnumPrntOutp
{
  gnrcPrntEnumPrntOutpParent,
}
