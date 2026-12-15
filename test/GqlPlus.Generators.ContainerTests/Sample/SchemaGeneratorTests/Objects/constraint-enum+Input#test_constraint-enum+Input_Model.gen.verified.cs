//HintName: test_constraint-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumInp
  : GqlpModelBase
  , ItestCnstEnumInp
{
  public ItestRefCnstEnumInp<testEnumCnstEnumInp>? AsEnumCnstEnumInpcnstEnumInp { get; set; }
  public ItestCnstEnumInpObject? As_CnstEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstEnumInpObject
  : GqlpModelBase
  , ItestCnstEnumInpObject
{

  public testCnstEnumInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumInp<TType>
  : GqlpModelBase
  , ItestRefCnstEnumInp<TType>
{
  public ItestRefCnstEnumInpObject<TType>? As_RefCnstEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstEnumInpObject<TType>
  : GqlpModelBase
  , ItestRefCnstEnumInpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstEnumInpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
