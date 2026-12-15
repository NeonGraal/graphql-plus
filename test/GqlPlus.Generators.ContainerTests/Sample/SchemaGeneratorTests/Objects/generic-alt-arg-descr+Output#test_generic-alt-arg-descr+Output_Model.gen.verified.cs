//HintName: test_generic-alt-arg-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}generic-alt-arg-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_arg_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgDescrOutp<TType>
  : GqlpModelBase
  , ItestGnrcAltArgDescrOutp<TType>
{
  public ItestRefGnrcAltArgDescrOutp<TType>? AsRefGnrcAltArgDescrOutp { get; set; }
  public ItestGnrcAltArgDescrOutpObject<TType>? As_GnrcAltArgDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcAltArgDescrOutpObject<TType>
  : GqlpModelBase
  , ItestGnrcAltArgDescrOutpObject<TType>
{

  public testGnrcAltArgDescrOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgDescrOutp<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgDescrOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcAltArgDescrOutpObject<TRef>? As_RefGnrcAltArgDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcAltArgDescrOutpObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcAltArgDescrOutpObject<TRef>
{

  public testRefGnrcAltArgDescrOutpObject
    ()
  {
  }
}
