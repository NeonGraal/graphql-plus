//HintName: test_all_Model.gen.cs
// Generated from {CurrentDirectory}all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGuid
  : GqlpDomainString
  , ItestGuid
{
}

public class testMany
  : GqlpModelBase
  , ItestMany
{
  private object? _value;
  public bool HasA<T>() => _value is T;
  public T AsA<T>() => (T)_value!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testField
  : GqlpModelBase
  , ItestField
{
  public ItestFieldObject? As_Field { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldObject
  : GqlpModelBase
  , ItestFieldObject
{
  public ICollection<string> Strings { get; set; }

  public testFieldObject
    ( ICollection<string> pstrings
    )
  {
    Strings = pstrings;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testParam
  : GqlpModelBase
  , ItestParam
{
  public string? AsString { get; set; }
  public ItestParamObject? As_Param { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testParamObject
  : GqlpModelBase
  , ItestParamObject
{
  public ItestMany? AfterId { get; set; }
  public ItestMany BeforeId { get; set; }

  public testParamObject
    ( ItestMany pbeforeId
    )
  {
    BeforeId = pbeforeId;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAll
  : GqlpModelBase
  , ItestAll
{
  public string? AsString { get; set; }
  public ItestAllObject? As_All { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAllObject
  : GqlpModelBase
  , ItestAllObject
{
  public ItestField? Items(ItestParam? parameter)
    => null;
  public ItestField? Items()
    => null;

  public testAllObject
    ()
  {
  }
}
