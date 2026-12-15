//HintName: test_Introspection_Intf.gen.cs
// Generated from {CurrentDirectory}Introspection.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Introspection;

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
  ICollection<test_Resolution> Resolutions { get; }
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
  ICollection<test_TypeKind> Kinds { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Aliased
  : Itest_Named
{
  Itest_AliasedObject? As__Aliased { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AliasedObject
  : Itest_NamedObject
{
  ICollection<Itest_Name> Aliases { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Named
  : Itest_Described
{
  Itest_NamedObject? As__Named { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_NamedObject
  : Itest_DescribedObject
{
  Itest_Name Name { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Described
  : IGqlpInterfaceBase
{
  Itest_DescribedObject? As__Described { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DescribedObject
  : IGqlpInterfaceBase
{
  ICollection<string> Description { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AndType
  : Itest_Named
{
  Itest_Type? As_Type { get; }
  Itest_AndTypeObject? As__AndType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AndTypeObject
  : Itest_NamedObject
{
  Itest_Type Type { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Categories
  : Itest_AndType
{
  Itest_Category? As_Category { get; }
  Itest_CategoriesObject? As__Categories { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoriesObject
  : Itest_AndTypeObject
{
  Itest_Category Category { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Category
  : Itest_Aliased
{
  Itest_CategoryObject? As__Category { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoryObject
  : Itest_AliasedObject
{
  test_Resolution Resolution { get; }
  Itest_TypeRef<test_TypeKind> Output { get; }
  ICollection<Itest_Modifiers> Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_Resolution
{
  Parallel,
  Sequential,
  Single,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Directives
  : Itest_AndType
{
  Itest_Directive? As_Directive { get; }
  Itest_DirectivesObject? As__Directives { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DirectivesObject
  : Itest_AndTypeObject
{
  Itest_Directive Directive { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Directive
  : Itest_Aliased
{
  Itest_DirectiveObject? As__Directive { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DirectiveObject
  : Itest_AliasedObject
{
  Itest_InputFieldType? Parameter { get; }
  bool Repeatable { get; }
  IDictionary<test_Location, GqlpUnit> Locations { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_Location
{
  Operation,
  Variable,
  Field,
  Inline,
  Spread,
  Fragment,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Operations
  : Itest_AndType
{
  Itest_Operation? As_Operation { get; }
  Itest_OperationsObject? As__Operations { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OperationsObject
  : Itest_AndTypeObject
{
  Itest_Operation Operation { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpDirectives
  : Itest_Named
{
  Itest_OpDirectivesObject? As__OpDirectives { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpDirectivesObject
  : Itest_NamedObject
{
  ICollection<Itest_OpDirective> Directives { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Operation
  : Itest_Aliased
{
  Itest_OperationObject? As__Operation { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OperationObject
  : Itest_AliasedObject
{
  Itest_Name Category { get; }
  IDictionary<Itest_Name, Itest_OpVariable> Variables { get; }
  ICollection<Itest_OpDirective> Directives { get; }
  IDictionary<Itest_Name, Itest_OpFragment> Fragments { get; }
  Itest_OpResult? Result { get; }
  IDictionary<Itest_Path, ICollection<Itest_OpSelection>> Selections { get; }
  ICollection<Itest_Modifiers> Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpVariable
  : Itest_OpDirectives
{
  Itest_OpVariableObject? As__OpVariable { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpVariableObject
  : Itest_OpDirectivesObject
{
  Itest_TypeRef<test_TypeKind> Type { get; }
  ICollection<Itest_Modifiers> Modifiers { get; }
  GqlpValue? DefaultValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpDirective
  : Itest_Named
{
  Itest_OpDirectiveObject? As__OpDirective { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpDirectiveObject
  : Itest_NamedObject
{
  Itest_OpArgument? Argument { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpFragment
  : Itest_OpDirectives
{
  Itest_OpFragmentObject? As__OpFragment { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpFragmentObject
  : Itest_OpDirectivesObject
{
  Itest_TypeRef<test_TypeKind> Type { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgument
  : IGqlpInterfaceBase
{
  Itest_OpArgValue? As_OpArgValue { get; }
  Itest_OpArgList? As_OpArgList { get; }
  Itest_OpArgMap? As_OpArgMap { get; }
  Itest_OpArgumentObject? As__OpArgument { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgumentObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgValue
  : IGqlpInterfaceBase
{
  GqlpValue? AsValue { get; }
  Itest_OpArgValueObject? As__OpArgValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgValueObject
  : IGqlpInterfaceBase
{
  Itest_Name Variable { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgList
  : IGqlpInterfaceBase
{
  ICollection<Itest_OpArgValue>? As_OpArgValue { get; }
  Itest_OpArgListObject? As__OpArgList { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgListObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgMap
  : IGqlpInterfaceBase
{
  IDictionary<GqlpScalar, Itest_OpArgValue>? As_OpArgValue { get; }
  Itest_OpArgMapObject? As__OpArgMap { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpArgMapObject
  : IGqlpInterfaceBase
{
  Itest_OpArgValue Value { get; }
  Itest_Name ByVariable { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpResult
  : IGqlpInterfaceBase
{
  Itest_OpResultObject? As__OpResult { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpResultObject
  : IGqlpInterfaceBase
{
  Itest_TypeRef<test_SimpleKind> Domain { get; }
  Itest_OpArgument? Argument { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Path
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpSelection
  : IGqlpInterfaceBase
{
  Itest_OpField? As_OpField { get; }
  Itest_OpSpread? As_OpSpread { get; }
  Itest_OpInline? As_OpInline { get; }
  Itest_OpSelectionObject? As__OpSelection { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpSelectionObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOpSelectionBase
  : IGqlpInterfaceBase
{
  ItestOpSelectionBaseObject? As_OpSelectionBase { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOpSelectionBaseObject
  : IGqlpInterfaceBase
{
  ICollection<Itest_OpDirective> Directives { get; }
  ICollection<Itest_Modifiers> Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpField
  : ItestOpSelectionBase
{
  Itest_OpFieldObject? As__OpField { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpFieldObject
  : ItestOpSelectionBaseObject
{
  string Name { get; }
  string? FieldAlias { get; }
  Itest_OpArgument? Argument { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpInline
  : ItestOpSelectionBase
{
  Itest_OpInlineObject? As__OpInline { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpInlineObject
  : ItestOpSelectionBaseObject
{
  Itest_TypeRef<test_TypeKind>? Type { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpSpread
  : ItestOpSelectionBase
{
  Itest_OpSpreadObject? As__OpSpread { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OpSpreadObject
  : ItestOpSelectionBaseObject
{
  string Fragment { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Setting
  : Itest_Named
{
  Itest_SettingObject? As__Setting { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_SettingObject
  : Itest_NamedObject
{
  GqlpValue Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Type
  : IGqlpInterfaceBase
{
  Itest_BaseType<test_TypeKind>? As_TypeKindBasic { get; }
  Itest_BaseType<test_TypeKind>? As_TypeKindInternal { get; }
  Itest_BaseDomain<test_DomainKind, Itest_DomainTrueFalse, Itest_DomainItemTrueFalse>? As_DomainKindBoolean { get; }
  Itest_BaseDomain<test_DomainKind, Itest_DomainLabel, Itest_DomainItemLabel>? As_DomainKindEnum { get; }
  Itest_BaseDomain<test_DomainKind, Itest_DomainRange, Itest_DomainItemRange>? As_DomainKindNumber { get; }
  Itest_BaseDomain<test_DomainKind, Itest_DomainRegex, Itest_DomainItemRegex>? As_DomainKindString { get; }
  Itest_ParentType<test_TypeKind, Itest_Aliased, Itest_EnumLabel>? As_TypeKindEnum { get; }
  Itest_ParentType<test_TypeKind, Itest_UnionRef, Itest_UnionMember>? As_TypeKindUnion { get; }
  Itest_TypeObject<test_TypeKind, Itest_DualField>? As_TypeKindDual { get; }
  Itest_TypeObject<test_TypeKind, Itest_InputField>? As_TypeKindInput { get; }
  Itest_TypeObject<test_TypeKind, Itest_OutputField>? As_TypeKindOutput { get; }
  Itest_TypeObject? As__Type { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseType<TTypeKind>
  : Itest_Aliased
{
  Itest_BaseTypeObject<TTypeKind>? As__BaseType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseTypeObject<TTypeKind>
  : Itest_AliasedObject
{
  TTypeKind TypeKind { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ChildType<TTypeKind,TParent>
  : Itest_BaseType<TTypeKind>
{
  Itest_ChildTypeObject<TTypeKind,TParent>? As__ChildType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ChildTypeObject<TTypeKind,TParent>
  : Itest_BaseTypeObject<TTypeKind>
{
  TParent Parent { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ParentType<TTypeKind,TItem,TAllItem>
  : Itest_ChildType<TTypeKind, Itest_Named>
{
  Itest_ParentTypeObject<TTypeKind,TItem,TAllItem>? As__ParentType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ParentTypeObject<TTypeKind,TItem,TAllItem>
  : Itest_ChildTypeObject<TTypeKind, Itest_Named>
{
  ICollection<TItem> Items { get; }
  ICollection<TAllItem> AllItems { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_SimpleKind
{
  Basic,
  Enum,
  Internal,
  Domain,
  Union,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_TypeKind
{
  Basic = test_SimpleKind.Basic,
  Enum = test_SimpleKind.Enum,
  Internal = test_SimpleKind.Internal,
  Domain = test_SimpleKind.Domain,
  Union = test_SimpleKind.Union,
  Dual,
  Input,
  Output,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeRef<TTypeKind>
  : Itest_Named
{
  Itest_TypeRefObject<TTypeKind>? As__TypeRef { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeRefObject<TTypeKind>
  : Itest_NamedObject
{
  TTypeKind TypeKind { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeSimple
  : IGqlpInterfaceBase
{
  Itest_TypeRef<test_TypeKind>? As_TypeKindBasic { get; }
  Itest_TypeRef<test_TypeKind>? As_TypeKindEnum { get; }
  Itest_TypeRef<test_TypeKind>? As_TypeKindDomain { get; }
  Itest_TypeRef<test_TypeKind>? As_TypeKindUnion { get; }
  Itest_TypeSimpleObject? As__TypeSimple { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeSimpleObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Collections
  : IGqlpInterfaceBase
{
  Itest_Modifier<test_ModifierKind>? As_ModifierKindList { get; }
  Itest_ModifierKeyed<test_ModifierKind>? As_ModifierKindDictionary { get; }
  Itest_ModifierKeyed<test_ModifierKind>? As_ModifierKindTypeParam { get; }
  Itest_CollectionsObject? As__Collections { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CollectionsObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ModifierKeyed<TModifierKind>
  : Itest_Modifier<TModifierKind>
{
  Itest_ModifierKeyedObject<TModifierKind>? As__ModifierKeyed { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ModifierKeyedObject<TModifierKind>
  : Itest_ModifierObject<TModifierKind>
{
  Itest_TypeSimple By { get; }
  bool IsOptional { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Modifiers
  : IGqlpInterfaceBase
{
  Itest_Modifier<test_ModifierKind>? As_ModifierKindRequired { get; }
  Itest_Modifier<test_ModifierKind>? As_ModifierKindOptional { get; }
  Itest_Collections? As_Collections { get; }
  Itest_ModifiersObject? As__Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ModifiersObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_ModifierKind
{
  Req,
  Required = Req,
  Opt,
  Optional = Opt,
  List,
  Dict,
  Dictionary = Dict,
  Param,
  TypeParam = Param,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Modifier<TModifierKind>
  : IGqlpInterfaceBase
{
  Itest_ModifierObject<TModifierKind>? As__Modifier { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ModifierObject<TModifierKind>
  : IGqlpInterfaceBase
{
  TModifierKind ModifierKind { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_DomainKind
{
  Boolean,
  Enum,
  Number,
  String,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRef<TDomainKind>
  : Itest_TypeRef<test_TypeKind>
{
  Itest_DomainRefObject<TDomainKind>? As__DomainRef { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRefObject<TDomainKind>
  : Itest_TypeRefObject<test_TypeKind>
{
  TDomainKind DomainKind { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseDomain<TDomainKind,TItem,TDomainItem>
  : Itest_ParentType<test_TypeKind, TItem, TDomainItem>
{
  Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem>? As__BaseDomain { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem>
  : Itest_ParentTypeObject<test_TypeKind, TItem, TDomainItem>
{
  TDomainKind DomainKind { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseDomainItem
  : Itest_Described
{
  Itest_BaseDomainItemObject? As__BaseDomainItem { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BaseDomainItemObject
  : Itest_DescribedObject
{
  bool Exclude { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItem<TItem>
  : IGqlpInterfaceBase
{
  TItem? As_Parent { get; }
  Itest_DomainItemObject<TItem>? As__DomainItem { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemObject<TItem>
  : IGqlpInterfaceBase
{
  Itest_Name Domain { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainValue<TDomainKind,TValue>
  : Itest_DomainRef<TDomainKind>
{
  TValue? Asvalue { get; }
  Itest_DomainValueObject<TDomainKind,TValue>? As__DomainValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainValueObject<TDomainKind,TValue>
  : Itest_DomainRefObject<TDomainKind>
{
  TValue Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BasicValue
  : IGqlpInterfaceBase
{
  bool? AsBoolean { get; }
  Itest_EnumValue? As_EnumValue { get; }
  decimal? AsNumber { get; }
  string? AsString { get; }
  Itest_BasicValueObject? As__BasicValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_BasicValueObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainTrueFalse
  : Itest_BaseDomainItem
{
  Itest_DomainTrueFalseObject? As__DomainTrueFalse { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainTrueFalseObject
  : Itest_BaseDomainItemObject
{
  bool Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemTrueFalse
  : Itest_DomainItem<Itest_DomainTrueFalse>
{
  Itest_DomainItemTrueFalseObject? As__DomainItemTrueFalse { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemTrueFalseObject
  : Itest_DomainItemObject<Itest_DomainTrueFalse>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainLabel
  : Itest_BaseDomainItem
{
  Itest_DomainLabelObject? As__DomainLabel { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainLabelObject
  : Itest_BaseDomainItemObject
{
  Itest_EnumValue Label { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemLabel
  : Itest_DomainItem<Itest_DomainLabel>
{
  Itest_DomainItemLabelObject? As__DomainItemLabel { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemLabelObject
  : Itest_DomainItemObject<Itest_DomainLabel>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRange
  : Itest_BaseDomainItem
{
  Itest_DomainRangeObject? As__DomainRange { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRangeObject
  : Itest_BaseDomainItemObject
{
  decimal? Lower { get; }
  decimal? Upper { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemRange
  : Itest_DomainItem<Itest_DomainRange>
{
  Itest_DomainItemRangeObject? As__DomainItemRange { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemRangeObject
  : Itest_DomainItemObject<Itest_DomainRange>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRegex
  : Itest_BaseDomainItem
{
  Itest_DomainRegexObject? As__DomainRegex { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainRegexObject
  : Itest_BaseDomainItemObject
{
  string Pattern { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemRegex
  : Itest_DomainItem<Itest_DomainRegex>
{
  Itest_DomainItemRegexObject? As__DomainItemRegex { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DomainItemRegexObject
  : Itest_DomainItemObject<Itest_DomainRegex>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumLabel
  : Itest_Aliased
{
  Itest_EnumLabelObject? As__EnumLabel { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumLabelObject
  : Itest_AliasedObject
{
  Itest_Name EnumType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumValue
  : Itest_TypeRef<test_TypeKind>
{
  Itest_EnumValueObject? As__EnumValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumValueObject
  : Itest_TypeRefObject<test_TypeKind>
{
  Itest_Name Label { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_UnionRef
  : Itest_TypeRef<test_SimpleKind>
{
  Itest_UnionRefObject? As__UnionRef { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_UnionRefObject
  : Itest_TypeRefObject<test_SimpleKind>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_UnionMember
  : Itest_UnionRef
{
  Itest_UnionMemberObject? As__UnionMember { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_UnionMemberObject
  : Itest_UnionRefObject
{
  Itest_Name Union { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjectKind
  : IGqlpDomainEnum
{
  new test_TypeKind? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeObject<TObjectKind,TField>
  : Itest_ChildType<TObjectKind, Itest_ObjBase>
{
  Itest_TypeObjectObject<TObjectKind,TField>? As__TypeObject { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeObjectObject<TObjectKind,TField>
  : Itest_ChildTypeObject<TObjectKind, Itest_ObjBase>
{
  ICollection<Itest_ObjTypeParam> TypeParams { get; }
  ICollection<TField> Fields { get; }
  ICollection<Itest_ObjAlternate> Alternates { get; }
  ICollection<Itest_ObjectFor<TField>> AllFields { get; }
  ICollection<Itest_ObjectFor<Itest_ObjAlternate>> AllAlternates { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjTypeParam
  : Itest_Named
{
  Itest_ObjTypeParamObject? As__ObjTypeParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjTypeParamObject
  : Itest_NamedObject
{
  Itest_TypeRef<test_TypeKind> Constraint { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjBase
  : Itest_Named
{
  Itest_TypeParam? As_TypeParam { get; }
  Itest_ObjBaseObject? As__ObjBase { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjBaseObject
  : Itest_NamedObject
{
  ICollection<Itest_ObjTypeArg> TypeArgs { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjTypeArg
  : Itest_TypeRef<test_TypeKind>
{
  Itest_TypeParam? As_TypeParam { get; }
  Itest_ObjTypeArgObject? As__ObjTypeArg { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjTypeArgObject
  : Itest_TypeRefObject<test_TypeKind>
{
  Itest_Name? Label { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeParam
  : Itest_Described
{
  Itest_TypeParamObject? As__TypeParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_TypeParamObject
  : Itest_DescribedObject
{
  Itest_Name TypeParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjAlternate
  : IGqlpInterfaceBase
{
  Itest_ObjAlternateEnum? As_ObjAlternateEnum { get; }
  Itest_ObjAlternateObject? As__ObjAlternate { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjAlternateObject
  : IGqlpInterfaceBase
{
  Itest_ObjBase Type { get; }
  ICollection<Itest_Collections> Collections { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjAlternateEnum
  : Itest_TypeRef<test_TypeKind>
{
  Itest_ObjAlternateEnumObject? As__ObjAlternateEnum { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjAlternateEnumObject
  : Itest_TypeRefObject<test_TypeKind>
{
  Itest_Name Label { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjectFor<TFor>
  : IGqlpInterfaceBase
{
  TFor? As_Parent { get; }
  Itest_ObjectForObject<TFor>? As__ObjectFor { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjectForObject<TFor>
  : IGqlpInterfaceBase
{
  Itest_Name ObjectType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjField<TType>
  : Itest_Aliased
{
  Itest_ObjFieldObject<TType>? As__ObjField { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjFieldObject<TType>
  : Itest_AliasedObject
{
  TType Type { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjFieldType
  : Itest_ObjBase
{
  Itest_ObjFieldEnum? As_ObjFieldEnum { get; }
  Itest_ObjFieldTypeObject? As__ObjFieldType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjFieldTypeObject
  : Itest_ObjBaseObject
{
  ICollection<Itest_Modifiers> Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjFieldEnum
  : Itest_TypeRef<test_TypeKind>
{
  Itest_ObjFieldEnumObject? As__ObjFieldEnum { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjFieldEnumObject
  : Itest_TypeRefObject<test_TypeKind>
{
  Itest_Name Label { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ForParam<TType>
  : IGqlpInterfaceBase
{
  Itest_ObjAlternate? As_ObjAlternate { get; }
  Itest_ObjField<TType>? As_ObjField { get; }
  Itest_ForParamObject<TType>? As__ForParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ForParamObject<TType>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DualField
  : Itest_ObjField<Itest_ObjFieldType>
{
  Itest_DualFieldObject? As__DualField { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DualFieldObject
  : Itest_ObjFieldObject<Itest_ObjFieldType>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_InputField
  : Itest_ObjField<Itest_InputFieldType>
{
  Itest_InputFieldObject? As__InputField { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_InputFieldObject
  : Itest_ObjFieldObject<Itest_InputFieldType>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_InputFieldType
  : Itest_ObjFieldType
{
  Itest_InputFieldTypeObject? As__InputFieldType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_InputFieldTypeObject
  : Itest_ObjFieldTypeObject
{
  GqlpValue? DefaultValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OutputField
  : Itest_ObjField<Itest_ObjFieldType>
{
  Itest_OutputFieldObject? As__OutputField { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OutputFieldObject
  : Itest_ObjFieldObject<Itest_ObjFieldType>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OutputFieldType
  : Itest_ObjFieldType
{
  Itest_OutputFieldTypeObject? As__OutputFieldType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OutputFieldTypeObject
  : Itest_ObjFieldTypeObject
{
  Itest_InputFieldType? Parameter { get; }
}
