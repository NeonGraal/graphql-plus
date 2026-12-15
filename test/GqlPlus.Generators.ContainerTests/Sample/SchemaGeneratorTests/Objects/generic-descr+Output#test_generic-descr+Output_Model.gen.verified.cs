//HintName: test_generic-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcDescrOutp<TType>
  : GqlpModelBase
  , ItestGnrcDescrOutp<TType>
{
  public ItestGnrcDescrOutpObject<TType>? As_GnrcDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcDescrOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcDescrOutpObject<TType>
{
  public TType Field { get; set; }

  public testGnrcDescrOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
