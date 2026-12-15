//HintName: test_parent-field+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldInp
  : testRefPrntFieldInp
  , ItestPrntFieldInp
{
  public ItestPrntFieldInpObject? As_PrntFieldInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldInpObject
  : testRefPrntFieldInpObject
  , ItestPrntFieldInpObject
{
  public decimal Field { get; set; }

  public testPrntFieldInpObject
    ( decimal pparent
    , decimal pfield
    ) : base(pparent)
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldInp
  : GqlpModelBase
  , ItestRefPrntFieldInp
{
  public string? AsString { get; set; }
  public ItestRefPrntFieldInpObject? As_RefPrntFieldInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldInpObject
  : GqlpModelBase
  , ItestRefPrntFieldInpObject
{
  public decimal Parent { get; set; }

  public testRefPrntFieldInpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
