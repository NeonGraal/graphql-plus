//HintName: test_constraint-alt+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltInp<TType>
  : GqlpModelBase
  , ItestCnstAltInp<TType>
{
  public TType? Astype { get; set; }
  public ItestCnstAltInpObject<TType>? As_CnstAltInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltInpObject<TType>
  : GqlpModelBase
  , ItestCnstAltInpObject<TType>
{

  public testCnstAltInpObject
    ()
  {
  }
}
