//HintName: test_generic-alt-arg+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-arg+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_arg_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgInp<TType>
  : GqlpModelBase
  , ItestGnrcAltArgInp<TType>
{
  public ItestRefGnrcAltArgInp<TType>? AsRefGnrcAltArgInp { get; set; }
  public ItestGnrcAltArgInpObject<TType>? As_GnrcAltArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgInpObject<TType>
  : GqlpModelBase
  , ItestGnrcAltArgInpObject<TType>
{

  public testGnrcAltArgInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltArgInpObject<TRef>? As_RefGnrcAltArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgInpObject<TRef>
{

  public testRefGnrcAltArgInpObject
    ()
  {
  }
}
