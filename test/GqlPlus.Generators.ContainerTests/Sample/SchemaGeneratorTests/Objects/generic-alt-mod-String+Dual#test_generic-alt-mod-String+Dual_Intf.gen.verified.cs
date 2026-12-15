//HintName: test_generic-alt-mod-String+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-mod-String+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_mod_String_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltModStrDual<TRef>
  : IGqlpInterfaceBase
{
  IDictionary<string, TRef>? Asref { get; }
  ItestRefGnrcAltModStrDualObject<TRef>? As_RefGnrcAltModStrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltModStrDualObject<TRef>
  : IGqlpInterfaceBase
{
}
