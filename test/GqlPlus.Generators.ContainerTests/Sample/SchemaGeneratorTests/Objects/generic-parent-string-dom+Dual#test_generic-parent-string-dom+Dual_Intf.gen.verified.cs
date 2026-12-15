//HintName: test_generic-parent-string-dom+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-string-dom+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_string_dom_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntStrDomDual
  : ItestFieldGnrcPrntStrDomDual<ItestDomGnrcPrntStrDomDual>
{
  ItestGnrcPrntStrDomDualObject? As_GnrcPrntStrDomDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntStrDomDualObject
  : ItestFieldGnrcPrntStrDomDualObject<ItestDomGnrcPrntStrDomDual>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldGnrcPrntStrDomDual<TRef>
  : IGqlpInterfaceBase
{
  ItestFieldGnrcPrntStrDomDualObject<TRef>? As_FieldGnrcPrntStrDomDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldGnrcPrntStrDomDualObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDomGnrcPrntStrDomDual
  : IGqlpDomainString
{
}
