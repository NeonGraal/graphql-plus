//HintName: test_constraint-enum-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumPrntOutp
  : GqlpModelBase
  , ItestCnstEnumPrntOutp
{
  public ItestRefCnstEnumPrntOutp<testEnumCnstEnumPrntOutp>? AsEnumCnstEnumPrntOutpcnstEnumPrntOutp { get; set; }
  public ItestCnstEnumPrntOutpObject? As_CnstEnumPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumPrntOutpObject
  : GqlpModelBase
  , ItestCnstEnumPrntOutpObject
{

  public testCnstEnumPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumPrntOutp<TType>
  : GqlpModelBase
  , ItestRefCnstEnumPrntOutp<TType>
{
  public ItestRefCnstEnumPrntOutpObject<TType>? As_RefCnstEnumPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumPrntOutpObject<TType>
  : GqlpModelBase
  , ItestRefCnstEnumPrntOutpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstEnumPrntOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
