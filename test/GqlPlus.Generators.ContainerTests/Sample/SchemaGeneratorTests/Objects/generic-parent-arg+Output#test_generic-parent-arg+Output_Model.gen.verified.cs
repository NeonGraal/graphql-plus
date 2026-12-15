//HintName: test_generic-parent-arg+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-parent-arg+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_arg_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntArgOutp<TType>
  : testRefGnrcPrntArgOutp<TType>
  , ItestGnrcPrntArgOutp<TType>
{
  public ItestGnrcPrntArgOutpObject<TType>? As_GnrcPrntArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcPrntArgOutpObject<TType>
  : testRefGnrcPrntArgOutpObject<TType>
  , ItestGnrcPrntArgOutpObject<TType>
{

  public testGnrcPrntArgOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntArgOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcPrntArgOutpObject<TRef>? As_RefGnrcPrntArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcPrntArgOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcPrntArgOutpObject<TRef>
{

  public testRefGnrcPrntArgOutpObject
    ()
  {
  }
}
