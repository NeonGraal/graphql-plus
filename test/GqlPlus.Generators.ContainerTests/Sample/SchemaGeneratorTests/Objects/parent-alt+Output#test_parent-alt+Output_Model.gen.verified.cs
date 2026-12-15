//HintName: test_parent-alt+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltOutp
  : testRefPrntAltOutp
  , ItestPrntAltOutp
{
  public decimal? AsNumber { get; set; }
  public ItestPrntAltOutpObject? As_PrntAltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltOutpObject
  : testRefPrntAltOutpObject
  , ItestPrntAltOutpObject
{

  public testPrntAltOutpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltOutp
  : GqlpModelBase
  , ItestRefPrntAltOutp
{
  public string? AsString { get; set; }
  public ItestRefPrntAltOutpObject? As_RefPrntAltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltOutpObject
  : GqlpModelBase
  , ItestRefPrntAltOutpObject
{
  public decimal Parent { get; set; }

  public testRefPrntAltOutpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
