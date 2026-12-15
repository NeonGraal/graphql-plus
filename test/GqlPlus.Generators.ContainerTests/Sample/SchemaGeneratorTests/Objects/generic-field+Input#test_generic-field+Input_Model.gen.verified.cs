//HintName: test_generic-field+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcFieldInp<TType>
  : GqlpModelBase
  , ItestGnrcFieldInp<TType>
{
  public ItestGnrcFieldInpObject<TType>? As_GnrcFieldInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testGnrcFieldInpObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldInpObject<TType>
{
  public TType Field { get; set; }

  public testGnrcFieldInpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
