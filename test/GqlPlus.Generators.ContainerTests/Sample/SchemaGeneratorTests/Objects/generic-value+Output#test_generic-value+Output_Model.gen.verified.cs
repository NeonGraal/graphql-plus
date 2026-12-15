//HintName: test_generic-value+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-value+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcValueOutp
  : GqlpModelBase
  , ItestGnrcValueOutp
{
  public ItestRefGnrcValueOutp<testEnumGnrcValueOutp>? AsEnumGnrcValueOutpgnrcValueOutp { get; set; }
  public ItestGnrcValueOutpObject? As_GnrcValueOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcValueOutpObject
  : GqlpModelBase
  , ItestGnrcValueOutpObject
{

  public testGnrcValueOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcValueOutp<TType>
  : GqlpModelBase
  , ItestRefGnrcValueOutp<TType>
{
  public ItestRefGnrcValueOutpObject<TType>? As_RefGnrcValueOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcValueOutpObject<TType>
  : GqlpModelBase
  , ItestRefGnrcValueOutpObject<TType>
{
  public TType Field { get; set; }

  public testRefGnrcValueOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
