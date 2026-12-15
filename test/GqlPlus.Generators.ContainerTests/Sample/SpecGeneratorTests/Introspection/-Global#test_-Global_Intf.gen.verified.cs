//HintName: test_-Global_Intf.gen.cs
// Generated from {CurrentDirectory}-Global.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Global;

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
  Itest_TypeRef<Itest_TypeKind> Output { get; }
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
  Itest_TypeRef<Itest_TypeKind> Type { get; }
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
  Itest_TypeRef<Itest_TypeKind> Type { get; }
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
  Itest_TypeRef<Itest_SimpleKind> Domain { get; }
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
  Itest_TypeRef<Itest_TypeKind>? Type { get; }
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
