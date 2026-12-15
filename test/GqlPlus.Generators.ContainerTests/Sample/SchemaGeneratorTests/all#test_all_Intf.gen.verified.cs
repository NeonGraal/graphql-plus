//HintName: test_all_Intf.gen.cs
// Generated from {CurrentDirectory}all.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGuid
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testOne
{
  Two,
  Three,
}

public interface ItestMany
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestField
  : IGqlpInterfaceBase
{
  ItestFieldObject? As_Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObject
  : IGqlpInterfaceBase
{
  ICollection<string> Strings { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestParam
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestParamObject? As_Param { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestParamObject
  : IGqlpInterfaceBase
{
  ItestMany? AfterId { get; }
  ItestMany BeforeId { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAll
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAllObject? As_All { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAllObject
  : IGqlpInterfaceBase
{
  ItestField? Items(ItestParam? parameter);
  ItestField? Items();
}
