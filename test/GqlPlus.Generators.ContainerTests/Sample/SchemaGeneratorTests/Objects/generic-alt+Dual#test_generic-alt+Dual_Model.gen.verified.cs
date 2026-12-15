//HintName: test_generic-alt+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltDual<TType>
  : GqlpModelBase
  , ItestGnrcAltDual<TType>
{
  public TType? Astype { get; set; }
  public ItestGnrcAltDualObject<TType>? As_GnrcAltDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltDualObject<TType>
  : GqlpModelBase
  , ItestGnrcAltDualObject<TType>
{

  public testGnrcAltDualObject
    ()
  {
  }
}
