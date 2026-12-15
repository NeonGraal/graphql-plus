//HintName: test_generic-alt-simple+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltSmplOutp
  : GqlpModelBase
  , ItestGnrcAltSmplOutp
{
  public ItestRefGnrcAltSmplOutp<string>? AsRefGnrcAltSmplOutp { get; set; }
  public ItestGnrcAltSmplOutpObject? As_GnrcAltSmplOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltSmplOutpObject
  : GqlpModelBase
  , ItestGnrcAltSmplOutpObject
{

  public testGnrcAltSmplOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltSmplOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltSmplOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltSmplOutpObject<TRef>? As_RefGnrcAltSmplOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltSmplOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltSmplOutpObject<TRef>
{

  public testRefGnrcAltSmplOutpObject
    ()
  {
  }
}
