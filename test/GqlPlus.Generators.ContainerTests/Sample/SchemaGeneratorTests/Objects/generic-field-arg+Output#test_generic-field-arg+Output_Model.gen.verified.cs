//HintName: test_generic-field-arg+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgOutp<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgOutp<TType>
{
  public ItestGnrcFieldArgOutpObject<TType>? As_GnrcFieldArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgOutpObject<TType>
{
  public ItestRefGnrcFieldArgOutp<TType> Field { get; set; }

  public testGnrcFieldArgOutpObject
    ( ItestRefGnrcFieldArgOutp<TType> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldArgOutpObject<TRef>? As_RefGnrcFieldArgOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgOutpObject<TRef>
{

  public testRefGnrcFieldArgOutpObject
    ()
  {
  }
}
