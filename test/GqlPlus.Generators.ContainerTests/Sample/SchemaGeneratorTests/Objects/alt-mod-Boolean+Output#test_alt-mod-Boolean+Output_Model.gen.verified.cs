//HintName: test_alt-mod-Boolean+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModBoolOutp
  : GqlpModelBase
  , ItestAltModBoolOutp
{
  public IDictionary<bool, ItestAltAltModBoolOutp>? AsAltAltModBoolOutp { get; set; }
  public ItestAltModBoolOutpObject? As_AltModBoolOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltModBoolOutpObject
  : GqlpModelBase
  , ItestAltModBoolOutpObject
{

  public testAltModBoolOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModBoolOutp
  : GqlpModelBase
  , ItestAltAltModBoolOutp
{
  public string? AsString { get; set; }
  public ItestAltAltModBoolOutpObject? As_AltAltModBoolOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltModBoolOutpObject
  : GqlpModelBase
  , ItestAltAltModBoolOutpObject
{
  public decimal Alt { get; set; }

  public testAltAltModBoolOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
