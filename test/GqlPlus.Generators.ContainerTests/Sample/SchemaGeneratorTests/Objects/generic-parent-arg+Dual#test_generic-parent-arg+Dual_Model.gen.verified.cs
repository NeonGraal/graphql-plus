//HintName: test_generic-parent-arg+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-arg+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_arg_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntArgDual<TType>
  : testRefGnrcPrntArgDual<TType>
  , ItestGnrcPrntArgDual<TType>
{
  public ItestGnrcPrntArgDualObject<TType>? As_GnrcPrntArgDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcPrntArgDualObject<TType>
  : testRefGnrcPrntArgDualObject<TType>
  , ItestGnrcPrntArgDualObject<TType>
{

  public testGnrcPrntArgDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcPrntArgDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntArgDualObject<TRef>? As_RefGnrcPrntArgDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefGnrcPrntArgDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgDualObject<TRef>
{

  public testRefGnrcPrntArgDualObject
    ()
  {
  }
}
