//HintName: test_alt-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltEnumOutp
  : GqlpModelBase
  , ItestAltEnumOutp
{
  public testEnumAltEnumOutp? AsEnumAltEnumOutpaltEnumOutp { get; set; }
  public ItestAltEnumOutpObject? As_AltEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltEnumOutpObject
  : GqlpModelBase
  , ItestAltEnumOutpObject
{

  public testAltEnumOutpObject
    ()
  {
  }
}
