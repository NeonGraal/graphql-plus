//HintName: test_generic-alt-mod-String+Output_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-mod-String+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_mod_String_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltModStrOutp<TRef>
  : IGqlpInterfaceBase
{
  IDictionary<string, TRef>? Asref { get; }
  ItestRefGnrcAltModStrOutpObject<TRef>? As_RefGnrcAltModStrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcAltModStrOutpObject<TRef>
  : IGqlpInterfaceBase
{
}
