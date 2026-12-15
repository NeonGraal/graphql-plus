//HintName: test_Introspection_Model.gen.cs
// Generated from {CurrentDirectory}Introspection.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Introspection;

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
    ( ICollection<string> pdescription
    , Itest_Name pname
    ) : base(pdescription, pname)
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
  public ICollection<test_Resolution> Resolutions { get; set; }

  public test_CategoryFilterObject
    ( ICollection<Itest_NameFilter> pnames
    , ICollection<Itest_NameFilter> paliases
    , ICollection<test_Resolution> presolutions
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
  public ICollection<test_TypeKind> Kinds { get; set; }

  public test_TypeFilterObject
    ( ICollection<Itest_NameFilter> pnames
    , ICollection<Itest_NameFilter> paliases
    , ICollection<test_TypeKind> pkinds
    ) : base(pnames, paliases)
  {
    Kinds = pkinds;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Aliased
  : test_Named
  , Itest_Aliased
{
  public Itest_AliasedObject? As__Aliased { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AliasedObject
  : test_NamedObject
  , Itest_AliasedObject
{
  public ICollection<Itest_Name> Aliases { get; set; }

  public test_AliasedObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    ) : base(pdescription, pname)
  {
    Aliases = paliases;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Named
  : test_Described
  , Itest_Named
{
  public Itest_NamedObject? As__Named { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_NamedObject
  : test_DescribedObject
  , Itest_NamedObject
{
  public Itest_Name Name { get; set; }

  public test_NamedObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    ) : base(pdescription)
  {
    Name = pname;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Described
  : GqlpModelBase
  , Itest_Described
{
  public Itest_DescribedObject? As__Described { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DescribedObject
  : GqlpModelBase
  , Itest_DescribedObject
{
  public ICollection<string> Description { get; set; }

  public test_DescribedObject
    ( ICollection<string> pdescription
    )
  {
    Description = pdescription;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AndType
  : test_Named
  , Itest_AndType
{
  public Itest_Type? As_Type { get; set; }
  public Itest_AndTypeObject? As__AndType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AndTypeObject
  : test_NamedObject
  , Itest_AndTypeObject
{
  public Itest_Type Type { get; set; }

  public test_AndTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Type ptype
    ) : base(pdescription, pname)
  {
    Type = ptype;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Categories
  : test_AndType
  , Itest_Categories
{
  public Itest_Category? As_Category { get; set; }
  public Itest_CategoriesObject? As__Categories { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_CategoriesObject
  : test_AndTypeObject
  , Itest_CategoriesObject
{
  public Itest_Category Category { get; set; }

  public test_CategoriesObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Type ptype
    , Itest_Category pcategory
    ) : base(pdescription, pname, ptype)
  {
    Category = pcategory;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Category
  : test_Aliased
  , Itest_Category
{
  public Itest_CategoryObject? As__Category { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_CategoryObject
  : test_AliasedObject
  , Itest_CategoryObject
{
  public test_Resolution Resolution { get; set; }
  public Itest_TypeRef<test_TypeKind> Output { get; set; }
  public ICollection<Itest_Modifiers> Modifiers { get; set; }

  public test_CategoryObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , test_Resolution presolution
    , Itest_TypeRef<test_TypeKind> poutput
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, paliases)
  {
    Resolution = presolution;
    Output = poutput;
    Modifiers = pmodifiers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Directives
  : test_AndType
  , Itest_Directives
{
  public Itest_Directive? As_Directive { get; set; }
  public Itest_DirectivesObject? As__Directives { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DirectivesObject
  : test_AndTypeObject
  , Itest_DirectivesObject
{
  public Itest_Directive Directive { get; set; }

  public test_DirectivesObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Type ptype
    , Itest_Directive pdirective
    ) : base(pdescription, pname, ptype)
  {
    Directive = pdirective;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Directive
  : test_Aliased
  , Itest_Directive
{
  public Itest_DirectiveObject? As__Directive { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DirectiveObject
  : test_AliasedObject
  , Itest_DirectiveObject
{
  public Itest_InputFieldType? Parameter { get; set; }
  public bool Repeatable { get; set; }
  public IDictionary<test_Location, GqlpUnit> Locations { get; set; }

  public test_DirectiveObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , bool prepeatable
    , IDictionary<test_Location, GqlpUnit> plocations
    ) : base(pdescription, pname, paliases)
  {
    Repeatable = prepeatable;
    Locations = plocations;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Operations
  : test_AndType
  , Itest_Operations
{
  public Itest_Operation? As_Operation { get; set; }
  public Itest_OperationsObject? As__Operations { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OperationsObject
  : test_AndTypeObject
  , Itest_OperationsObject
{
  public Itest_Operation Operation { get; set; }

  public test_OperationsObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Type ptype
    , Itest_Operation poperation
    ) : base(pdescription, pname, ptype)
  {
    Operation = poperation;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpDirectives
  : test_Named
  , Itest_OpDirectives
{
  public Itest_OpDirectivesObject? As__OpDirectives { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpDirectivesObject
  : test_NamedObject
  , Itest_OpDirectivesObject
{
  public ICollection<Itest_OpDirective> Directives { get; set; }

  public test_OpDirectivesObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_OpDirective> pdirectives
    ) : base(pdescription, pname)
  {
    Directives = pdirectives;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Operation
  : test_Aliased
  , Itest_Operation
{
  public Itest_OperationObject? As__Operation { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OperationObject
  : test_AliasedObject
  , Itest_OperationObject
{
  public Itest_Name Category { get; set; }
  public IDictionary<Itest_Name, Itest_OpVariable> Variables { get; set; }
  public ICollection<Itest_OpDirective> Directives { get; set; }
  public IDictionary<Itest_Name, Itest_OpFragment> Fragments { get; set; }
  public Itest_OpResult? Result { get; set; }
  public IDictionary<Itest_Path, ICollection<Itest_OpSelection>> Selections { get; set; }
  public ICollection<Itest_Modifiers> Modifiers { get; set; }

  public test_OperationObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_Name pcategory
    , IDictionary<Itest_Name, Itest_OpVariable> pvariables
    , ICollection<Itest_OpDirective> pdirectives
    , IDictionary<Itest_Name, Itest_OpFragment> pfragments
    , IDictionary<Itest_Path, ICollection<Itest_OpSelection>> pselections
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, paliases)
  {
    Category = pcategory;
    Variables = pvariables;
    Directives = pdirectives;
    Fragments = pfragments;
    Selections = pselections;
    Modifiers = pmodifiers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpVariable
  : test_OpDirectives
  , Itest_OpVariable
{
  public Itest_OpVariableObject? As__OpVariable { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpVariableObject
  : test_OpDirectivesObject
  , Itest_OpVariableObject
{
  public Itest_TypeRef<test_TypeKind> Type { get; set; }
  public ICollection<Itest_Modifiers> Modifiers { get; set; }
  public GqlpValue? DefaultValue { get; set; }

  public test_OpVariableObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_OpDirective> pdirectives
    , Itest_TypeRef<test_TypeKind> ptype
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, pdirectives)
  {
    Type = ptype;
    Modifiers = pmodifiers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpDirective
  : test_Named
  , Itest_OpDirective
{
  public Itest_OpDirectiveObject? As__OpDirective { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpDirectiveObject
  : test_NamedObject
  , Itest_OpDirectiveObject
{
  public Itest_OpArgument? Argument { get; set; }

  public test_OpDirectiveObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    ) : base(pdescription, pname)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpFragment
  : test_OpDirectives
  , Itest_OpFragment
{
  public Itest_OpFragmentObject? As__OpFragment { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpFragmentObject
  : test_OpDirectivesObject
  , Itest_OpFragmentObject
{
  public Itest_TypeRef<test_TypeKind> Type { get; set; }

  public test_OpFragmentObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_OpDirective> pdirectives
    , Itest_TypeRef<test_TypeKind> ptype
    ) : base(pdescription, pname, pdirectives)
  {
    Type = ptype;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgument
  : GqlpModelBase
  , Itest_OpArgument
{
  public Itest_OpArgValue? As_OpArgValue { get; set; }
  public Itest_OpArgList? As_OpArgList { get; set; }
  public Itest_OpArgMap? As_OpArgMap { get; set; }
  public Itest_OpArgumentObject? As__OpArgument { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgumentObject
  : GqlpModelBase
  , Itest_OpArgumentObject
{

  public test_OpArgumentObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgValue
  : GqlpModelBase
  , Itest_OpArgValue
{
  public GqlpValue? AsValue { get; set; }
  public Itest_OpArgValueObject? As__OpArgValue { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgValueObject
  : GqlpModelBase
  , Itest_OpArgValueObject
{
  public Itest_Name Variable { get; set; }

  public test_OpArgValueObject
    ( Itest_Name pvariable
    )
  {
    Variable = pvariable;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgList
  : GqlpModelBase
  , Itest_OpArgList
{
  public ICollection<Itest_OpArgValue>? As_OpArgValue { get; set; }
  public Itest_OpArgListObject? As__OpArgList { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgListObject
  : GqlpModelBase
  , Itest_OpArgListObject
{

  public test_OpArgListObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgMap
  : GqlpModelBase
  , Itest_OpArgMap
{
  public IDictionary<GqlpScalar, Itest_OpArgValue>? As_OpArgValue { get; set; }
  public Itest_OpArgMapObject? As__OpArgMap { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpArgMapObject
  : GqlpModelBase
  , Itest_OpArgMapObject
{
  public Itest_OpArgValue Value { get; set; }
  public Itest_Name ByVariable { get; set; }

  public test_OpArgMapObject
    ( Itest_OpArgValue pvalue
    , Itest_Name pbyVariable
    )
  {
    Value = pvalue;
    ByVariable = pbyVariable;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpResult
  : GqlpModelBase
  , Itest_OpResult
{
  public Itest_OpResultObject? As__OpResult { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpResultObject
  : GqlpModelBase
  , Itest_OpResultObject
{
  public Itest_TypeRef<test_SimpleKind> Domain { get; set; }
  public Itest_OpArgument? Argument { get; set; }

  public test_OpResultObject
    ( Itest_TypeRef<test_SimpleKind> pdomain
    )
  {
    Domain = pdomain;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Path
  : GqlpDomainString
  , Itest_Path
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpSelection
  : GqlpModelBase
  , Itest_OpSelection
{
  public Itest_OpField? As_OpField { get; set; }
  public Itest_OpSpread? As_OpSpread { get; set; }
  public Itest_OpInline? As_OpInline { get; set; }
  public Itest_OpSelectionObject? As__OpSelection { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpSelectionObject
  : GqlpModelBase
  , Itest_OpSelectionObject
{

  public test_OpSelectionObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOpSelectionBase
  : GqlpModelBase
  , ItestOpSelectionBase
{
  public ItestOpSelectionBaseObject? As_OpSelectionBase { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOpSelectionBaseObject
  : GqlpModelBase
  , ItestOpSelectionBaseObject
{
  public ICollection<Itest_OpDirective> Directives { get; set; }
  public ICollection<Itest_Modifiers> Modifiers { get; set; }

  public testOpSelectionBaseObject
    ( ICollection<Itest_OpDirective> pdirectives
    , ICollection<Itest_Modifiers> pmodifiers
    )
  {
    Directives = pdirectives;
    Modifiers = pmodifiers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpField
  : testOpSelectionBase
  , Itest_OpField
{
  public Itest_OpFieldObject? As__OpField { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpFieldObject
  : testOpSelectionBaseObject
  , Itest_OpFieldObject
{
  public string Name { get; set; }
  public string? FieldAlias { get; set; }
  public Itest_OpArgument? Argument { get; set; }

  public test_OpFieldObject
    ( ICollection<Itest_OpDirective> pdirectives
    , ICollection<Itest_Modifiers> pmodifiers
    , string pname
    ) : base(pdirectives, pmodifiers)
  {
    Name = pname;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpInline
  : testOpSelectionBase
  , Itest_OpInline
{
  public Itest_OpInlineObject? As__OpInline { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpInlineObject
  : testOpSelectionBaseObject
  , Itest_OpInlineObject
{
  public Itest_TypeRef<test_TypeKind>? Type { get; set; }

  public test_OpInlineObject
    ( ICollection<Itest_OpDirective> pdirectives
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdirectives, pmodifiers)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpSpread
  : testOpSelectionBase
  , Itest_OpSpread
{
  public Itest_OpSpreadObject? As__OpSpread { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OpSpreadObject
  : testOpSelectionBaseObject
  , Itest_OpSpreadObject
{
  public string Fragment { get; set; }

  public test_OpSpreadObject
    ( ICollection<Itest_OpDirective> pdirectives
    , ICollection<Itest_Modifiers> pmodifiers
    , string pfragment
    ) : base(pdirectives, pmodifiers)
  {
    Fragment = pfragment;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Setting
  : test_Named
  , Itest_Setting
{
  public Itest_SettingObject? As__Setting { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_SettingObject
  : test_NamedObject
  , Itest_SettingObject
{
  public GqlpValue Value { get; set; }

  public test_SettingObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , GqlpValue pvalue
    ) : base(pdescription, pname)
  {
    Value = pvalue;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Type
  : GqlpModelBase
  , Itest_Type
{
  public Itest_BaseType<test_TypeKind>? As_TypeKindBasic { get; set; }
  public Itest_BaseType<test_TypeKind>? As_TypeKindInternal { get; set; }
  public Itest_BaseDomain<test_DomainKind, Itest_DomainTrueFalse, Itest_DomainItemTrueFalse>? As_DomainKindBoolean { get; set; }
  public Itest_BaseDomain<test_DomainKind, Itest_DomainLabel, Itest_DomainItemLabel>? As_DomainKindEnum { get; set; }
  public Itest_BaseDomain<test_DomainKind, Itest_DomainRange, Itest_DomainItemRange>? As_DomainKindNumber { get; set; }
  public Itest_BaseDomain<test_DomainKind, Itest_DomainRegex, Itest_DomainItemRegex>? As_DomainKindString { get; set; }
  public Itest_ParentType<test_TypeKind, Itest_Aliased, Itest_EnumLabel>? As_TypeKindEnum { get; set; }
  public Itest_ParentType<test_TypeKind, Itest_UnionRef, Itest_UnionMember>? As_TypeKindUnion { get; set; }
  public Itest_TypeObject<test_TypeKind, Itest_DualField>? As_TypeKindDual { get; set; }
  public Itest_TypeObject<test_TypeKind, Itest_InputField>? As_TypeKindInput { get; set; }
  public Itest_TypeObject<test_TypeKind, Itest_OutputField>? As_TypeKindOutput { get; set; }
  public Itest_TypeObject? As__Type { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeObject
  : GqlpModelBase
  , Itest_TypeObject
{

  public test_TypeObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseType<TTypeKind>
  : test_Aliased
  , Itest_BaseType<TTypeKind>
{
  public Itest_BaseTypeObject<TTypeKind>? As__BaseType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseTypeObject<TTypeKind>
  : test_AliasedObject
  , Itest_BaseTypeObject<TTypeKind>
{
  public TTypeKind TypeKind { get; set; }

  public test_BaseTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , TTypeKind ptypeKind
    ) : base(pdescription, pname, paliases)
  {
    TypeKind = ptypeKind;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ChildType<TTypeKind,TParent>
  : test_BaseType<TTypeKind>
  , Itest_ChildType<TTypeKind,TParent>
{
  public Itest_ChildTypeObject<TTypeKind,TParent>? As__ChildType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ChildTypeObject<TTypeKind,TParent>
  : test_BaseTypeObject<TTypeKind>
  , Itest_ChildTypeObject<TTypeKind,TParent>
{
  public TParent Parent { get; set; }

  public test_ChildTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , TTypeKind ptypeKind
    , TParent pparent
    ) : base(pdescription, pname, paliases, ptypeKind)
  {
    Parent = pparent;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ParentType<TTypeKind,TItem,TAllItem>
  : test_ChildType<TTypeKind, Itest_Named>
  , Itest_ParentType<TTypeKind,TItem,TAllItem>
{
  public Itest_ParentTypeObject<TTypeKind,TItem,TAllItem>? As__ParentType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ParentTypeObject<TTypeKind,TItem,TAllItem>
  : test_ChildTypeObject<TTypeKind, Itest_Named>
  , Itest_ParentTypeObject<TTypeKind,TItem,TAllItem>
{
  public ICollection<TItem> Items { get; set; }
  public ICollection<TAllItem> AllItems { get; set; }

  public test_ParentTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , TTypeKind ptypeKind
    , Itest_Named pparent
    , ICollection<TItem> pitems
    , ICollection<TAllItem> pallItems
    ) : base(pdescription, pname, paliases, ptypeKind, pparent)
  {
    Items = pitems;
    AllItems = pallItems;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeRef<TTypeKind>
  : test_Named
  , Itest_TypeRef<TTypeKind>
{
  public Itest_TypeRefObject<TTypeKind>? As__TypeRef { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeRefObject<TTypeKind>
  : test_NamedObject
  , Itest_TypeRefObject<TTypeKind>
{
  public TTypeKind TypeKind { get; set; }

  public test_TypeRefObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , TTypeKind ptypeKind
    ) : base(pdescription, pname)
  {
    TypeKind = ptypeKind;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeSimple
  : GqlpModelBase
  , Itest_TypeSimple
{
  public Itest_TypeRef<test_TypeKind>? As_TypeKindBasic { get; set; }
  public Itest_TypeRef<test_TypeKind>? As_TypeKindEnum { get; set; }
  public Itest_TypeRef<test_TypeKind>? As_TypeKindDomain { get; set; }
  public Itest_TypeRef<test_TypeKind>? As_TypeKindUnion { get; set; }
  public Itest_TypeSimpleObject? As__TypeSimple { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeSimpleObject
  : GqlpModelBase
  , Itest_TypeSimpleObject
{

  public test_TypeSimpleObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Collections
  : GqlpModelBase
  , Itest_Collections
{
  public Itest_Modifier<test_ModifierKind>? As_ModifierKindList { get; set; }
  public Itest_ModifierKeyed<test_ModifierKind>? As_ModifierKindDictionary { get; set; }
  public Itest_ModifierKeyed<test_ModifierKind>? As_ModifierKindTypeParam { get; set; }
  public Itest_CollectionsObject? As__Collections { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_CollectionsObject
  : GqlpModelBase
  , Itest_CollectionsObject
{

  public test_CollectionsObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ModifierKeyed<TModifierKind>
  : test_Modifier<TModifierKind>
  , Itest_ModifierKeyed<TModifierKind>
{
  public Itest_ModifierKeyedObject<TModifierKind>? As__ModifierKeyed { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ModifierKeyedObject<TModifierKind>
  : test_ModifierObject<TModifierKind>
  , Itest_ModifierKeyedObject<TModifierKind>
{
  public Itest_TypeSimple By { get; set; }
  public bool IsOptional { get; set; }

  public test_ModifierKeyedObject
    ( TModifierKind pmodifierKind
    , Itest_TypeSimple pby
    , bool pisOptional
    ) : base(pmodifierKind)
  {
    By = pby;
    IsOptional = pisOptional;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Modifiers
  : GqlpModelBase
  , Itest_Modifiers
{
  public Itest_Modifier<test_ModifierKind>? As_ModifierKindRequired { get; set; }
  public Itest_Modifier<test_ModifierKind>? As_ModifierKindOptional { get; set; }
  public Itest_Collections? As_Collections { get; set; }
  public Itest_ModifiersObject? As__Modifiers { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ModifiersObject
  : GqlpModelBase
  , Itest_ModifiersObject
{

  public test_ModifiersObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Modifier<TModifierKind>
  : GqlpModelBase
  , Itest_Modifier<TModifierKind>
{
  public Itest_ModifierObject<TModifierKind>? As__Modifier { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ModifierObject<TModifierKind>
  : GqlpModelBase
  , Itest_ModifierObject<TModifierKind>
{
  public TModifierKind ModifierKind { get; set; }

  public test_ModifierObject
    ( TModifierKind pmodifierKind
    )
  {
    ModifierKind = pmodifierKind;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRef<TDomainKind>
  : test_TypeRef<test_TypeKind>
  , Itest_DomainRef<TDomainKind>
{
  public Itest_DomainRefObject<TDomainKind>? As__DomainRef { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRefObject<TDomainKind>
  : test_TypeRefObject<test_TypeKind>
  , Itest_DomainRefObject<TDomainKind>
{
  public TDomainKind DomainKind { get; set; }

  public test_DomainRefObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , TDomainKind pdomainKind
    ) : base(pdescription, pname, test_TypeKind.Domain)
  {
    DomainKind = pdomainKind;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseDomain<TDomainKind,TItem,TDomainItem>
  : test_ParentType<test_TypeKind, TItem, TDomainItem>
  , Itest_BaseDomain<TDomainKind,TItem,TDomainItem>
{
  public Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem>? As__BaseDomain { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseDomainObject<TDomainKind,TItem,TDomainItem>
  : test_ParentTypeObject<test_TypeKind, TItem, TDomainItem>
  , Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem>
{
  public TDomainKind DomainKind { get; set; }

  public test_BaseDomainObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_Named pparent
    , ICollection<TItem> pitems
    , ICollection<TDomainItem> pallItems
    , TDomainKind pdomainKind
    ) : base(pdescription, pname, paliases, test_TypeKind.Domain, pparent, pitems, pallItems)
  {
    DomainKind = pdomainKind;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseDomainItem
  : test_Described
  , Itest_BaseDomainItem
{
  public Itest_BaseDomainItemObject? As__BaseDomainItem { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BaseDomainItemObject
  : test_DescribedObject
  , Itest_BaseDomainItemObject
{
  public bool Exclude { get; set; }

  public test_BaseDomainItemObject
    ( ICollection<string> pdescription
    , bool pexclude
    ) : base(pdescription)
  {
    Exclude = pexclude;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItem<TItem>
  : GqlpModelBase
  , Itest_DomainItem<TItem>
{
  public TItem? As_Parent { get; set; }
  public Itest_DomainItemObject<TItem>? As__DomainItem { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemObject<TItem>
  : GqlpModelBase
  , Itest_DomainItemObject<TItem>
{
  public Itest_Name Domain { get; set; }

  public test_DomainItemObject
    ( Itest_Name pdomain
    )
  {
    Domain = pdomain;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainValue<TDomainKind,TValue>
  : test_DomainRef<TDomainKind>
  , Itest_DomainValue<TDomainKind,TValue>
{
  public TValue? Asvalue { get; set; }
  public Itest_DomainValueObject<TDomainKind,TValue>? As__DomainValue { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainValueObject<TDomainKind,TValue>
  : test_DomainRefObject<TDomainKind>
  , Itest_DomainValueObject<TDomainKind,TValue>
{
  public TValue Value { get; set; }

  public test_DomainValueObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , TDomainKind pdomainKind
    , TValue pvalue
    ) : base(pdescription, pname, pdomainKind)
  {
    Value = pvalue;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BasicValue
  : GqlpModelBase
  , Itest_BasicValue
{
  public bool? AsBoolean { get; set; }
  public Itest_EnumValue? As_EnumValue { get; set; }
  public decimal? AsNumber { get; set; }
  public string? AsString { get; set; }
  public Itest_BasicValueObject? As__BasicValue { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_BasicValueObject
  : GqlpModelBase
  , Itest_BasicValueObject
{

  public test_BasicValueObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainTrueFalse
  : test_BaseDomainItem
  , Itest_DomainTrueFalse
{
  public Itest_DomainTrueFalseObject? As__DomainTrueFalse { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainTrueFalseObject
  : test_BaseDomainItemObject
  , Itest_DomainTrueFalseObject
{
  public bool Value { get; set; }

  public test_DomainTrueFalseObject
    ( ICollection<string> pdescription
    , bool pexclude
    , bool pvalue
    ) : base(pdescription, pexclude)
  {
    Value = pvalue;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemTrueFalse
  : test_DomainItem<Itest_DomainTrueFalse>
  , Itest_DomainItemTrueFalse
{
  public Itest_DomainItemTrueFalseObject? As__DomainItemTrueFalse { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemTrueFalseObject
  : test_DomainItemObject<Itest_DomainTrueFalse>
  , Itest_DomainItemTrueFalseObject
{

  public test_DomainItemTrueFalseObject
    ( Itest_Name pdomain
    ) : base(pdomain)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainLabel
  : test_BaseDomainItem
  , Itest_DomainLabel
{
  public Itest_DomainLabelObject? As__DomainLabel { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainLabelObject
  : test_BaseDomainItemObject
  , Itest_DomainLabelObject
{
  public Itest_EnumValue Label { get; set; }

  public test_DomainLabelObject
    ( ICollection<string> pdescription
    , bool pexclude
    , Itest_EnumValue plabel
    ) : base(pdescription, pexclude)
  {
    Label = plabel;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemLabel
  : test_DomainItem<Itest_DomainLabel>
  , Itest_DomainItemLabel
{
  public Itest_DomainItemLabelObject? As__DomainItemLabel { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemLabelObject
  : test_DomainItemObject<Itest_DomainLabel>
  , Itest_DomainItemLabelObject
{

  public test_DomainItemLabelObject
    ( Itest_Name pdomain
    ) : base(pdomain)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRange
  : test_BaseDomainItem
  , Itest_DomainRange
{
  public Itest_DomainRangeObject? As__DomainRange { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRangeObject
  : test_BaseDomainItemObject
  , Itest_DomainRangeObject
{
  public decimal? Lower { get; set; }
  public decimal? Upper { get; set; }

  public test_DomainRangeObject
    ( ICollection<string> pdescription
    , bool pexclude
    ) : base(pdescription, pexclude)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemRange
  : test_DomainItem<Itest_DomainRange>
  , Itest_DomainItemRange
{
  public Itest_DomainItemRangeObject? As__DomainItemRange { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemRangeObject
  : test_DomainItemObject<Itest_DomainRange>
  , Itest_DomainItemRangeObject
{

  public test_DomainItemRangeObject
    ( Itest_Name pdomain
    ) : base(pdomain)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRegex
  : test_BaseDomainItem
  , Itest_DomainRegex
{
  public Itest_DomainRegexObject? As__DomainRegex { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainRegexObject
  : test_BaseDomainItemObject
  , Itest_DomainRegexObject
{
  public string Pattern { get; set; }

  public test_DomainRegexObject
    ( ICollection<string> pdescription
    , bool pexclude
    , string ppattern
    ) : base(pdescription, pexclude)
  {
    Pattern = ppattern;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemRegex
  : test_DomainItem<Itest_DomainRegex>
  , Itest_DomainItemRegex
{
  public Itest_DomainItemRegexObject? As__DomainItemRegex { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DomainItemRegexObject
  : test_DomainItemObject<Itest_DomainRegex>
  , Itest_DomainItemRegexObject
{

  public test_DomainItemRegexObject
    ( Itest_Name pdomain
    ) : base(pdomain)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumLabel
  : test_Aliased
  , Itest_EnumLabel
{
  public Itest_EnumLabelObject? As__EnumLabel { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumLabelObject
  : test_AliasedObject
  , Itest_EnumLabelObject
{
  public Itest_Name EnumType { get; set; }

  public test_EnumLabelObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_Name penumType
    ) : base(pdescription, pname, paliases)
  {
    EnumType = penumType;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumValue
  : test_TypeRef<test_TypeKind>
  , Itest_EnumValue
{
  public Itest_EnumValueObject? As__EnumValue { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumValueObject
  : test_TypeRefObject<test_TypeKind>
  , Itest_EnumValueObject
{
  public Itest_Name Label { get; set; }

  public test_EnumValueObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Name plabel
    ) : base(pdescription, pname, test_TypeKind.Enum)
  {
    Label = plabel;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionRef
  : test_TypeRef<test_SimpleKind>
  , Itest_UnionRef
{
  public Itest_UnionRefObject? As__UnionRef { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionRefObject
  : test_TypeRefObject<test_SimpleKind>
  , Itest_UnionRefObject
{

  public test_UnionRefObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , test_SimpleKind ptypeKind
    ) : base(pdescription, pname, ptypeKind)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionMember
  : test_UnionRef
  , Itest_UnionMember
{
  public Itest_UnionMemberObject? As__UnionMember { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionMemberObject
  : test_UnionRefObject
  , Itest_UnionMemberObject
{
  public Itest_Name Union { get; set; }

  public test_UnionMemberObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , test_SimpleKind ptypeKind
    , Itest_Name punion
    ) : base(pdescription, pname, ptypeKind)
  {
    Union = punion;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjectKind
  : GqlpDomainEnum
  , Itest_ObjectKind
{
  public new test_TypeKind? Value { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeObject<TObjectKind,TField>
  : test_ChildType<TObjectKind, Itest_ObjBase>
  , Itest_TypeObject<TObjectKind,TField>
{
  public Itest_TypeObjectObject<TObjectKind,TField>? As__TypeObject { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeObjectObject<TObjectKind,TField>
  : test_ChildTypeObject<TObjectKind, Itest_ObjBase>
  , Itest_TypeObjectObject<TObjectKind,TField>
{
  public ICollection<Itest_ObjTypeParam> TypeParams { get; set; }
  public ICollection<TField> Fields { get; set; }
  public ICollection<Itest_ObjAlternate> Alternates { get; set; }
  public ICollection<Itest_ObjectFor<TField>> AllFields { get; set; }
  public ICollection<Itest_ObjectFor<Itest_ObjAlternate>> AllAlternates { get; set; }

  public test_TypeObjectObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , TObjectKind ptypeKind
    , Itest_ObjBase pparent
    , ICollection<Itest_ObjTypeParam> ptypeParams
    , ICollection<TField> pfields
    , ICollection<Itest_ObjAlternate> palternates
    , ICollection<Itest_ObjectFor<TField>> pallFields
    , ICollection<Itest_ObjectFor<Itest_ObjAlternate>> pallAlternates
    ) : base(pdescription, pname, paliases, ptypeKind, pparent)
  {
    TypeParams = ptypeParams;
    Fields = pfields;
    Alternates = palternates;
    AllFields = pallFields;
    AllAlternates = pallAlternates;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjTypeParam
  : test_Named
  , Itest_ObjTypeParam
{
  public Itest_ObjTypeParamObject? As__ObjTypeParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjTypeParamObject
  : test_NamedObject
  , Itest_ObjTypeParamObject
{
  public Itest_TypeRef<test_TypeKind> Constraint { get; set; }

  public test_ObjTypeParamObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_TypeRef<test_TypeKind> pconstraint
    ) : base(pdescription, pname)
  {
    Constraint = pconstraint;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjBase
  : test_Named
  , Itest_ObjBase
{
  public Itest_TypeParam? As_TypeParam { get; set; }
  public Itest_ObjBaseObject? As__ObjBase { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjBaseObject
  : test_NamedObject
  , Itest_ObjBaseObject
{
  public ICollection<Itest_ObjTypeArg> TypeArgs { get; set; }

  public test_ObjBaseObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_ObjTypeArg> ptypeArgs
    ) : base(pdescription, pname)
  {
    TypeArgs = ptypeArgs;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjTypeArg
  : test_TypeRef<test_TypeKind>
  , Itest_ObjTypeArg
{
  public Itest_TypeParam? As_TypeParam { get; set; }
  public Itest_ObjTypeArgObject? As__ObjTypeArg { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjTypeArgObject
  : test_TypeRefObject<test_TypeKind>
  , Itest_ObjTypeArgObject
{
  public Itest_Name? Label { get; set; }

  public test_ObjTypeArgObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , test_TypeKind ptypeKind
    ) : base(pdescription, pname, ptypeKind)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeParam
  : test_Described
  , Itest_TypeParam
{
  public Itest_TypeParamObject? As__TypeParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_TypeParamObject
  : test_DescribedObject
  , Itest_TypeParamObject
{
  public Itest_Name TypeParam { get; set; }

  public test_TypeParamObject
    ( ICollection<string> pdescription
    , Itest_Name ptypeParam
    ) : base(pdescription)
  {
    TypeParam = ptypeParam;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjAlternate
  : GqlpModelBase
  , Itest_ObjAlternate
{
  public Itest_ObjAlternateEnum? As_ObjAlternateEnum { get; set; }
  public Itest_ObjAlternateObject? As__ObjAlternate { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjAlternateObject
  : GqlpModelBase
  , Itest_ObjAlternateObject
{
  public Itest_ObjBase Type { get; set; }
  public ICollection<Itest_Collections> Collections { get; set; }

  public test_ObjAlternateObject
    ( Itest_ObjBase ptype
    , ICollection<Itest_Collections> pcollections
    )
  {
    Type = ptype;
    Collections = pcollections;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjAlternateEnum
  : test_TypeRef<test_TypeKind>
  , Itest_ObjAlternateEnum
{
  public Itest_ObjAlternateEnumObject? As__ObjAlternateEnum { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjAlternateEnumObject
  : test_TypeRefObject<test_TypeKind>
  , Itest_ObjAlternateEnumObject
{
  public Itest_Name Label { get; set; }

  public test_ObjAlternateEnumObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Name plabel
    ) : base(pdescription, pname, test_TypeKind.Enum)
  {
    Label = plabel;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjectFor<TFor>
  : GqlpModelBase
  , Itest_ObjectFor<TFor>
{
  public TFor? As_Parent { get; set; }
  public Itest_ObjectForObject<TFor>? As__ObjectFor { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjectForObject<TFor>
  : GqlpModelBase
  , Itest_ObjectForObject<TFor>
{
  public Itest_Name ObjectType { get; set; }

  public test_ObjectForObject
    ( Itest_Name pobjectType
    )
  {
    ObjectType = pobjectType;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjField<TType>
  : test_Aliased
  , Itest_ObjField<TType>
{
  public Itest_ObjFieldObject<TType>? As__ObjField { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjFieldObject<TType>
  : test_AliasedObject
  , Itest_ObjFieldObject<TType>
{
  public TType Type { get; set; }

  public test_ObjFieldObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , TType ptype
    ) : base(pdescription, pname, paliases)
  {
    Type = ptype;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjFieldType
  : test_ObjBase
  , Itest_ObjFieldType
{
  public Itest_ObjFieldEnum? As_ObjFieldEnum { get; set; }
  public Itest_ObjFieldTypeObject? As__ObjFieldType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjFieldTypeObject
  : test_ObjBaseObject
  , Itest_ObjFieldTypeObject
{
  public ICollection<Itest_Modifiers> Modifiers { get; set; }

  public test_ObjFieldTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_ObjTypeArg> ptypeArgs
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, ptypeArgs)
  {
    Modifiers = pmodifiers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjFieldEnum
  : test_TypeRef<test_TypeKind>
  , Itest_ObjFieldEnum
{
  public Itest_ObjFieldEnumObject? As__ObjFieldEnum { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ObjFieldEnumObject
  : test_TypeRefObject<test_TypeKind>
  , Itest_ObjFieldEnumObject
{
  public Itest_Name Label { get; set; }

  public test_ObjFieldEnumObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Name plabel
    ) : base(pdescription, pname, test_TypeKind.Enum)
  {
    Label = plabel;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ForParam<TType>
  : GqlpModelBase
  , Itest_ForParam<TType>
{
  public Itest_ObjAlternate? As_ObjAlternate { get; set; }
  public Itest_ObjField<TType>? As_ObjField { get; set; }
  public Itest_ForParamObject<TType>? As__ForParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_ForParamObject<TType>
  : GqlpModelBase
  , Itest_ForParamObject<TType>
{

  public test_ForParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DualField
  : test_ObjField<Itest_ObjFieldType>
  , Itest_DualField
{
  public Itest_DualFieldObject? As__DualField { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DualFieldObject
  : test_ObjFieldObject<Itest_ObjFieldType>
  , Itest_DualFieldObject
{

  public test_DualFieldObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_ObjFieldType ptype
    ) : base(pdescription, pname, paliases, ptype)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_InputField
  : test_ObjField<Itest_InputFieldType>
  , Itest_InputField
{
  public Itest_InputFieldObject? As__InputField { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_InputFieldObject
  : test_ObjFieldObject<Itest_InputFieldType>
  , Itest_InputFieldObject
{

  public test_InputFieldObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_InputFieldType ptype
    ) : base(pdescription, pname, paliases, ptype)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_InputFieldType
  : test_ObjFieldType
  , Itest_InputFieldType
{
  public Itest_InputFieldTypeObject? As__InputFieldType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_InputFieldTypeObject
  : test_ObjFieldTypeObject
  , Itest_InputFieldTypeObject
{
  public GqlpValue? DefaultValue { get; set; }

  public test_InputFieldTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_ObjTypeArg> ptypeArgs
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, ptypeArgs, pmodifiers)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OutputField
  : test_ObjField<Itest_ObjFieldType>
  , Itest_OutputField
{
  public Itest_OutputFieldObject? As__OutputField { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OutputFieldObject
  : test_ObjFieldObject<Itest_ObjFieldType>
  , Itest_OutputFieldObject
{

  public test_OutputFieldObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    , Itest_ObjFieldType ptype
    ) : base(pdescription, pname, paliases, ptype)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OutputFieldType
  : test_ObjFieldType
  , Itest_OutputFieldType
{
  public Itest_OutputFieldTypeObject? As__OutputFieldType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_OutputFieldTypeObject
  : test_ObjFieldTypeObject
  , Itest_OutputFieldTypeObject
{
  public Itest_InputFieldType? Parameter { get; set; }

  public test_OutputFieldTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_ObjTypeArg> ptypeArgs
    , ICollection<Itest_Modifiers> pmodifiers
    ) : base(pdescription, pname, ptypeArgs, pmodifiers)
  {
  }
}
