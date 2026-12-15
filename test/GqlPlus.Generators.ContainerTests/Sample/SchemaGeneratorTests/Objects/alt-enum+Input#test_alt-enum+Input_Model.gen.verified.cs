//HintName: test_alt-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltEnumInp
  : GqlpModelBase
  , ItestAltEnumInp
{
  public testEnumAltEnumInp? AsEnumAltEnumInpaltEnumInp { get; set; }
  public ItestAltEnumInpObject? As_AltEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltEnumInpObject
  : GqlpModelBase
  , ItestAltEnumInpObject
{

  public testAltEnumInpObject
    ()
  {
  }
}
