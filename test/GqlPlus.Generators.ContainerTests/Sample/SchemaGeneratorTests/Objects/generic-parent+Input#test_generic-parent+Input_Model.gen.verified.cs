//HintName: test_generic-parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntInp<TType>
  : GqlpModelBase
  , ItestGnrcPrntInp<TType>
{
  public TType? As_Parent { get; set; }
  public ItestGnrcPrntInpObject<TType>? As_GnrcPrntInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntInpObject<TType>
  : GqlpModelBase
  , ItestGnrcPrntInpObject<TType>
{

  public testGnrcPrntInpObject
    ()
  {
  }
}
