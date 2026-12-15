//HintName: test_generic-alt-mod-String+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-mod-String+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_mod_String_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltModStrOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrOutp<TRef>
{
  public IDictionary<string, TRef>? Asref { get; set; }
  public ItestRefGnrcAltModStrOutpObject<TRef>? As_RefGnrcAltModStrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltModStrOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltModStrOutpObject<TRef>
{

  public testRefGnrcAltModStrOutpObject
    ()
  {
  }
}
