//HintName: test_generic-alt+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltOutp<TType>
  : GqlpModelBase
  , ItestGnrcAltOutp<TType>
{
  public TType? Astype { get; set; }
  public ItestGnrcAltOutpObject<TType>? As_GnrcAltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcAltOutpObject<TType>
{

  public testGnrcAltOutpObject
    ()
  {
  }
}
