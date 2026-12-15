//HintName: test_constraint-alt+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltOutp<TType>
  : GqlpModelBase
  , ItestCnstAltOutp<TType>
{
  public TType? Astype { get; set; }
  public ItestCnstAltOutpObject<TType>? As_CnstAltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltOutpObject<TType>
  : GqlpModelBase
  , ItestCnstAltOutpObject<TType>
{

  public testCnstAltOutpObject
    ()
  {
  }
}
