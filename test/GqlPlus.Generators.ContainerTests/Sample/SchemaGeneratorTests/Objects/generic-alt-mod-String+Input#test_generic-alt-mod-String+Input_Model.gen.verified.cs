//HintName: test_generic-alt-mod-String+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-mod-String+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_mod_String_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltModStrInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrInp<TRef>
{
  public IDictionary<string, TRef>? Asref { get; set; }
  public ItestRefGnrcAltModStrInpObject<TRef>? As_RefGnrcAltModStrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltModStrInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrInpObject<TRef>
{

  public testRefGnrcAltModStrInpObject
    ()
  {
  }
}
