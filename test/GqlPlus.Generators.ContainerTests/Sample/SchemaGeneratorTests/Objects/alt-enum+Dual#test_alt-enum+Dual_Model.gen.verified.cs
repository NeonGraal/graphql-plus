//HintName: test_alt-enum+Dual_Model.gen.cs
// Generated from {CurrentDirectory}alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltEnumDual
  : GqlpModelBase
  , ItestAltEnumDual
{
  public testEnumAltEnumDual? AsEnumAltEnumDualaltEnumDual { get; set; }
  public ItestAltEnumDualObject? As_AltEnumDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltEnumDualObject
  : GqlpModelBase
  , ItestAltEnumDualObject
{

  public testAltEnumDualObject
    ()
  {
  }
}
