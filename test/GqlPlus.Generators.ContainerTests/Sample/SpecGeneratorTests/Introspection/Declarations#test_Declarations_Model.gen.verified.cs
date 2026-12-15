//HintName: test_Declarations_Model.gen.cs
// Generated from {CurrentDirectory}Declarations.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Declarations;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Schema
  : test_Named
  , Itest_Schema
{
  public Itest_SchemaObject? As__Schema { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_SchemaObject
  : test_NamedObject
  , Itest_SchemaObject
{
  public IDictionary<Itest_Name, Itest_Categories>? Categories(Itest_CategoryFilter? parameter)
    => null;
  public IDictionary<Itest_Name, Itest_Categories>? Categories()
    => null;
  public IDictionary<Itest_Name, Itest_Directives>? Directives(Itest_Filter? parameter)
    => null;
  public IDictionary<Itest_Name, Itest_Directives>? Directives()
    => null;
  public IDictionary<Itest_Name, Itest_Operations>? Operations(Itest_Filter? parameter)
    => null;
  public IDictionary<Itest_Name, Itest_Operations>? Operations()
    => null;
  public IDictionary<Itest_Name, Itest_Type>? Types(Itest_TypeFilter? parameter)
    => null;
  public IDictionary<Itest_Name, Itest_Type>? Types()
    => null;
  public IDictionary<Itest_Name, Itest_Setting>? Settings(Itest_Filter? parameter)
    => null;
  public IDictionary<Itest_Name, Itest_Setting>? Settings()
    => null;

  public test_SchemaObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Name
  : GqlpDomainString
  , Itest_Name
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Filter
  : GqlpModelBase
  , Itest_Filter
{
  public ICollection<Itest_NameFilter>? As_NameFilter { get; set; }
  public Itest_FilterObject? As__Filter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_FilterObject
  : GqlpModelBase
  , Itest_FilterObject
{
  public ICollection<Itest_NameFilter> Names { get; set; }
  public bool? MatchAliases { get; set; }
  public ICollection<Itest_NameFilter> Aliases { get; set; }
  public bool? ReturnByAlias { get; set; }
  public bool? ReturnReferencedTypes { get; set; }

  public test_FilterObject
    ( ICollection<Itest_NameFilter> pnames
    , ICollection<Itest_NameFilter> paliases
    )
  {
    Names = pnames;
    Aliases = paliases;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_NameFilter
  : GqlpDomainString
  , Itest_NameFilter
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_CategoryFilter
  : test_Filter
  , Itest_CategoryFilter
{
  public Itest_CategoryFilterObject? As__CategoryFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_CategoryFilterObject
  : test_FilterObject
  , Itest_CategoryFilterObject
{
  public ICollection<Itest_Resolution> Resolutions { get; set; }

  public test_CategoryFilterObject
    ( ICollection<Itest_NameFilter> pnames
    , ICollection<Itest_NameFilter> paliases
    , ICollection<Itest_Resolution> presolutions
    ) : base(pnames, paliases)
  {
    Resolutions = presolutions;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeFilter
  : test_Filter
  , Itest_TypeFilter
{
  public Itest_TypeFilterObject? As__TypeFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeFilterObject
  : test_FilterObject
  , Itest_TypeFilterObject
{
  public ICollection<Itest_TypeKind> Kinds { get; set; }

  public test_TypeFilterObject
    ( ICollection<Itest_NameFilter> pnames
    , ICollection<Itest_NameFilter> paliases
    , ICollection<Itest_TypeKind> pkinds
    ) : base(pnames, paliases)
  {
    Kinds = pkinds;
  }
}
