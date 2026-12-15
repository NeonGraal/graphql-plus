//HintName: test_output-parent-generic_Model.gen.cs
// Generated from {CurrentDirectory}output-parent-generic.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_generic;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpPrntGnrc
  : GqlpModelBase
  , ItestOutpPrntGnrc
{
  public ItestRefOutpPrntGnrc<testEnumOutpPrntGnrc>? AsEnumOutpPrntGnrcprnt_outpPrntGnrc { get; set; }
  public ItestOutpPrntGnrcObject? As_OutpPrntGnrc { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpPrntGnrcObject
  : GqlpModelBase
  , ItestOutpPrntGnrcObject
{

  public testOutpPrntGnrcObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefOutpPrntGnrc<TType>
  : GqlpModelBase
  , ItestRefOutpPrntGnrc<TType>
{
  public ItestRefOutpPrntGnrcObject<TType>? As_RefOutpPrntGnrc { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefOutpPrntGnrcObject<TType>
  : GqlpModelBase
  , ItestRefOutpPrntGnrcObject<TType>
{
  public TType Field { get; set; }

  public testRefOutpPrntGnrcObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
