//HintName: test_generic-parent-arg+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-arg+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_arg_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntArgInp<TType>
  : testRefGnrcPrntArgInp<TType>
  , ItestGnrcPrntArgInp<TType>
{
  public ItestGnrcPrntArgInpObject<TType>? As_GnrcPrntArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntArgInpObject<TType>
  : testRefGnrcPrntArgInpObject<TType>
  , ItestGnrcPrntArgInpObject<TType>
{

  public testGnrcPrntArgInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntArgInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntArgInpObject<TRef>? As_RefGnrcPrntArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntArgInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgInpObject<TRef>
{

  public testRefGnrcPrntArgInpObject
    ()
  {
  }
}
