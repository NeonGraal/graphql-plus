//HintName: test_generic-alt-arg+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-arg+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_arg_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgOutp<TType>
  : GqlpModelBase
  , ItestGnrcAltArgOutp<TType>
{
  public ItestRefGnrcAltArgOutp<TType>? AsRefGnrcAltArgOutp { get; set; }
  public ItestGnrcAltArgOutpObject<TType>? As_GnrcAltArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcAltArgOutpObject<TType>
{

  public testGnrcAltArgOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltArgOutpObject<TRef>? As_RefGnrcAltArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgOutpObject<TRef>
{

  public testRefGnrcAltArgOutpObject
    ()
  {
  }
}
