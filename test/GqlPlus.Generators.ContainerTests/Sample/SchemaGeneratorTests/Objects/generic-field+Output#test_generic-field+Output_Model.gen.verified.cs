//HintName: test_generic-field+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-field+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldOutp<TType>
  : GqlpModelBase
  , ItestGnrcFieldOutp<TType>
{
  public ItestGnrcFieldOutpObject<TType>? As_GnrcFieldOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldOutpObject<TType>
{
  public TType Field { get; set; }

  public testGnrcFieldOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
