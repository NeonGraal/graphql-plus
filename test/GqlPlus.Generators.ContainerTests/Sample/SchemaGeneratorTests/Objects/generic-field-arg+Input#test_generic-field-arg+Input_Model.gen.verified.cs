//HintName: test_generic-field-arg+Input_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgInp<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgInp<TType>
{
  public ItestGnrcFieldArgInpObject<TType>? As_GnrcFieldArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgInpObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgInpObject<TType>
{
  public ItestRefGnrcFieldArgInp<TType> Field { get; set; }

  public testGnrcFieldArgInpObject
    ( ItestRefGnrcFieldArgInp<TType> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgInp<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldArgInpObject<TRef>? As_RefGnrcFieldArgInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgInpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgInpObject<TRef>
{

  public testRefGnrcFieldArgInpObject
    ()
  {
  }
}
