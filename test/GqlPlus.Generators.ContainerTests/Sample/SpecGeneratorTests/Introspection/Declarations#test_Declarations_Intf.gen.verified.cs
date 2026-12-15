//HintName: test_Declarations_Intf.gen.cs
// Generated from {CurrentDirectory}Declarations.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Declarations;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Schema
  : Itest_Named
{
  Itest_SchemaObject? As__Schema { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_SchemaObject
  : Itest_NamedObject
{
  IDictionary<Itest_Name, Itest_Categories>? Categories(Itest_CategoryFilter? parameter);
  IDictionary<Itest_Name, Itest_Categories>? Categories();
  IDictionary<Itest_Name, Itest_Directives>? Directives(Itest_Filter? parameter);
  IDictionary<Itest_Name, Itest_Directives>? Directives();
  IDictionary<Itest_Name, Itest_Operations>? Operations(Itest_Filter? parameter);
  IDictionary<Itest_Name, Itest_Operations>? Operations();
  IDictionary<Itest_Name, Itest_Type>? Types(Itest_TypeFilter? parameter);
  IDictionary<Itest_Name, Itest_Type>? Types();
  IDictionary<Itest_Name, Itest_Setting>? Settings(Itest_Filter? parameter);
  IDictionary<Itest_Name, Itest_Setting>? Settings();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Name
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Filter
  : IGqlpInterfaceBase
{
  ICollection<Itest_NameFilter>? As_NameFilter { get; }
  Itest_FilterObject? As__Filter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_FilterObject
  : IGqlpInterfaceBase
{
  ICollection<Itest_NameFilter> Names { get; }
  bool? MatchAliases { get; }
  ICollection<Itest_NameFilter> Aliases { get; }
  bool? ReturnByAlias { get; }
  bool? ReturnReferencedTypes { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_NameFilter
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoryFilter
  : Itest_Filter
{
  Itest_CategoryFilterObject? As__CategoryFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoryFilterObject
  : Itest_FilterObject
{
  ICollection<Itest_Resolution> Resolutions { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeFilter
  : Itest_Filter
{
  Itest_TypeFilterObject? As__TypeFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeFilterObject
  : Itest_FilterObject
{
  ICollection<Itest_TypeKind> Kinds { get; }
}
