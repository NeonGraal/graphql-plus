//HintName: test_constraint-alt+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDual<TType>
  : GqlpModelBase
  , ItestCnstAltDual<TType>
{
  public TType? Astype { get; set; }
  public ItestCnstAltDualObject<TType>? As_CnstAltDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDualObject<TType>
  : GqlpModelBase
  , ItestCnstAltDualObject<TType>
{

  public testCnstAltDualObject
    ()
  {
  }
}
