//HintName: test_constraint-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumOutp
  : GqlpModelBase
  , ItestCnstEnumOutp
{
  public ItestRefCnstEnumOutp<testEnumCnstEnumOutp>? AsEnumCnstEnumOutpcnstEnumOutp { get; set; }
  public ItestCnstEnumOutpObject? As_CnstEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumOutpObject
  : GqlpModelBase
  , ItestCnstEnumOutpObject
{

  public testCnstEnumOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumOutp<TType>
  : GqlpModelBase
  , ItestRefCnstEnumOutp<TType>
{
  public ItestRefCnstEnumOutpObject<TType>? As_RefCnstEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumOutpObject<TType>
  : GqlpModelBase
  , ItestRefCnstEnumOutpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstEnumOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
