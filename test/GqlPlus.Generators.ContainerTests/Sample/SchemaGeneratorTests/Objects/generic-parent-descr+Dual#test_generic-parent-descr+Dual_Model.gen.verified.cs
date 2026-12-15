//HintName: test_generic-parent-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDescrDual<TType>
  : GqlpModelBase
  , ItestGnrcPrntDescrDual<TType>
{
  public TType? As_Parent { get; set; }
  public ItestGnrcPrntDescrDualObject<TType>? As_GnrcPrntDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntDescrDualObject<TType>
  : GqlpModelBase
  , ItestGnrcPrntDescrDualObject<TType>
{

  public testGnrcPrntDescrDualObject
    ()
  {
  }
}
