//HintName: test_generic-value+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-value+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcValueInp
  : GqlpModelBase
  , ItestGnrcValueInp
{
  public ItestRefGnrcValueInp<testEnumGnrcValueInp>? AsEnumGnrcValueInpgnrcValueInp { get; set; }
  public ItestGnrcValueInpObject? As_GnrcValueInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcValueInpObject
  : GqlpModelBase
  , ItestGnrcValueInpObject
{

  public testGnrcValueInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcValueInp<TType>
  : GqlpModelBase
  , ItestRefGnrcValueInp<TType>
{
  public ItestRefGnrcValueInpObject<TType>? As_RefGnrcValueInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcValueInpObject<TType>
  : GqlpModelBase
  , ItestRefGnrcValueInpObject<TType>
{
  public TType Field { get; set; }

  public testRefGnrcValueInpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
