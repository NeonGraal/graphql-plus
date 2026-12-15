//HintName: test_generic-alt-mod-String+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-mod-String+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_mod_String_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcAltModStrDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrDual<TRef>
{
  public IDictionary<string, TRef>? Asref { get; set; }
  public ItestRefGnrcAltModStrDualObject<TRef>? As_RefGnrcAltModStrDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcAltModStrDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrDualObject<TRef>
{

  public testRefGnrcAltModStrDualObject
    ()
  {
  }
}
