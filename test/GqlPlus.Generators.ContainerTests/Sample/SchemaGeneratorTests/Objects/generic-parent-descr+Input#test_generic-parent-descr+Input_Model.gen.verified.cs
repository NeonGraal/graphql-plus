//HintName: test_generic-parent-descr+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDescrInp<TType>
  : GqlpModelBase
  , ItestGnrcPrntDescrInp<TType>
{
  public TType? As_Parent { get; set; }
  public ItestGnrcPrntDescrInpObject<TType>? As_GnrcPrntDescrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDescrInpObject<TType>
  : GqlpModelBase
  , ItestGnrcPrntDescrInpObject<TType>
{

  public testGnrcPrntDescrInpObject
    ()
  {
  }
}
