//HintName: test_Introspection_Enc.gen.cs
// Generated from {CurrentDirectory}Introspection.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Introspection;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_SchemaEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_SchemaObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  public IGqlpValue Encode(Itest_SchemaObject input)
    => _itest_Named.Encode(input);

  internal static test_SchemaEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NameEncoder : IEncoder<Itest_Name>
{
  public IGqlpValue Encode(Itest_Name input)
    => input.Value!.Encode();

  internal static test_NameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_FilterEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_FilterObject>
{
  private readonly Encoder<Itest_NameFilter> _itest_NameFilter = encoders.EncoderFor<Itest_NameFilter>();
  public IGqlpValue Encode(Itest_FilterObject input)
    => new GqlpUnit()
      .AddList("names", input.Names, _itest_NameFilter)
      .AddIf(input.MatchAliases is not null, onTrue: t => t.Add("matchAliases", input.MatchAliases!.Encode()))
      .AddList("aliases", input.Aliases, _itest_NameFilter)
      .AddIf(input.ReturnByAlias is not null, onTrue: t => t.Add("returnByAlias", input.ReturnByAlias!.Encode()))
      .AddIf(input.ReturnReferencedTypes is not null, onTrue: t => t.Add("returnReferencedTypes", input.ReturnReferencedTypes!.Encode()));

  internal static test_FilterEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NameFilterEncoder : IEncoder<Itest_NameFilter>
{
  public IGqlpValue Encode(Itest_NameFilter input)
    => input.Value!.Encode();

  internal static test_NameFilterEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CategoryFilterEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_CategoryFilterObject>
{
  private readonly Encoder<Itest_FilterObject> _itest_Filter = encoders.EncoderFor<Itest_FilterObject>();
  public IGqlpValue Encode(Itest_CategoryFilterObject input)
    => _itest_Filter.Encode(input)
      .Add("resolutions", input.Resolutions.Encode());

  internal static test_CategoryFilterEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeFilterEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_TypeFilterObject>
{
  private readonly Encoder<Itest_FilterObject> _itest_Filter = encoders.EncoderFor<Itest_FilterObject>();
  public IGqlpValue Encode(Itest_TypeFilterObject input)
    => _itest_Filter.Encode(input)
      .Add("kinds", input.Kinds.Encode());

  internal static test_TypeFilterEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_AliasedEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_AliasedObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_AliasedObject input)
    => _itest_Named.Encode(input)
      .AddList("aliases", input.Aliases, _itest_Name);

  internal static test_AliasedEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NamedEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_NamedObject>
{
  private readonly Encoder<Itest_DescribedObject> _itest_Described = encoders.EncoderFor<Itest_DescribedObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_NamedObject input)
    => _itest_Described.Encode(input)
      .AddEncoded("name", input.Name, _itest_Name);

  internal static test_NamedEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DescribedEncoder : IEncoder<Itest_DescribedObject>
{
  public IGqlpValue Encode(Itest_DescribedObject input)
    => new GqlpUnit()
      .Add("description", input.Description.Encode());

  internal static test_DescribedEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_AndTypeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_AndTypeObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_Type> _itest_Type = encoders.EncoderFor<Itest_Type>();
  public IGqlpValue Encode(Itest_AndTypeObject input)
    => _itest_Named.Encode(input)
      .AddEncoded("type", input.Type, _itest_Type);

  internal static test_AndTypeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CategoriesEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_CategoriesObject>
{
  private readonly Encoder<Itest_AndTypeObject> _itest_AndType = encoders.EncoderFor<Itest_AndTypeObject>();
  private readonly Encoder<Itest_Category> _itest_Category = encoders.EncoderFor<Itest_Category>();
  public IGqlpValue Encode(Itest_CategoriesObject input)
    => _itest_AndType.Encode(input)
      .AddEncoded("category", input.Category, _itest_Category);

  internal static test_CategoriesEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CategoryEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_CategoryObject>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<Itest_TypeRef<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_TypeKind>>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  public IGqlpValue Encode(Itest_CategoryObject input)
    => _itest_Aliased.Encode(input)
      .AddEnum("resolution", input.Resolution)
      .AddEncoded("output", input.Output, _itest_TypeRef)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers);

  internal static test_CategoryEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ResolutionEncoder : IEncoder<test_Resolution>
{
  public IGqlpValue Encode(test_Resolution input)
    => input.EncodeEnum("_Resolution");

  internal static test_ResolutionEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DirectivesEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DirectivesObject>
{
  private readonly Encoder<Itest_AndTypeObject> _itest_AndType = encoders.EncoderFor<Itest_AndTypeObject>();
  private readonly Encoder<Itest_Directive> _itest_Directive = encoders.EncoderFor<Itest_Directive>();
  public IGqlpValue Encode(Itest_DirectivesObject input)
    => _itest_AndType.Encode(input)
      .AddEncoded("directive", input.Directive, _itest_Directive);

  internal static test_DirectivesEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DirectiveEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DirectiveObject>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<Itest_InputFieldType> _itest_InputFieldType = encoders.EncoderFor<Itest_InputFieldType>();
  public IGqlpValue Encode(Itest_DirectiveObject input)
    => _itest_Aliased.Encode(input)
      .AddEncoded("parameter", input.Parameter, _itest_InputFieldType)
      .Add("repeatable", input.Repeatable.Encode());

  internal static test_DirectiveEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_LocationEncoder : IEncoder<test_Location>
{
  public IGqlpValue Encode(test_Location input)
    => input.EncodeEnum("_Location");

  internal static test_LocationEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OperationsEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OperationsObject>
{
  private readonly Encoder<Itest_AndTypeObject> _itest_AndType = encoders.EncoderFor<Itest_AndTypeObject>();
  private readonly Encoder<Itest_Operation> _itest_Operation = encoders.EncoderFor<Itest_Operation>();
  public IGqlpValue Encode(Itest_OperationsObject input)
    => _itest_AndType.Encode(input)
      .AddEncoded("operation", input.Operation, _itest_Operation);

  internal static test_OperationsEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpDirectivesEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpDirectivesObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_OpDirective> _itest_OpDirective = encoders.EncoderFor<Itest_OpDirective>();
  public IGqlpValue Encode(Itest_OpDirectivesObject input)
    => _itest_Named.Encode(input)
      .AddList("directives", input.Directives, _itest_OpDirective);

  internal static test_OpDirectivesEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OperationEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OperationObject>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  private readonly Encoder<Itest_OpDirective> _itest_OpDirective = encoders.EncoderFor<Itest_OpDirective>();
  private readonly Encoder<Itest_OpResult> _itest_OpResult = encoders.EncoderFor<Itest_OpResult>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  public IGqlpValue Encode(Itest_OperationObject input)
    => _itest_Aliased.Encode(input)
      .AddEncoded("category", input.Category, _itest_Name)
      .AddList("directives", input.Directives, _itest_OpDirective)
      .AddEncoded("result", input.Result, _itest_OpResult)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers);

  internal static test_OperationEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpVariableEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpVariableObject>
{
  private readonly Encoder<Itest_OpDirectivesObject> _itest_OpDirectives = encoders.EncoderFor<Itest_OpDirectivesObject>();
  private readonly Encoder<Itest_TypeRef<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_TypeKind>>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  private readonly Encoder<GqlpValue> _gqlpValue = encoders.EncoderFor<GqlpValue>();
  public IGqlpValue Encode(Itest_OpVariableObject input)
    => _itest_OpDirectives.Encode(input)
      .AddEncoded("type", input.Type, _itest_TypeRef)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers)
      .AddEncoded("defaultValue", input.DefaultValue, _gqlpValue);

  internal static test_OpVariableEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpDirectiveEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpDirectiveObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_OpArgument> _itest_OpArgument = encoders.EncoderFor<Itest_OpArgument>();
  public IGqlpValue Encode(Itest_OpDirectiveObject input)
    => _itest_Named.Encode(input)
      .AddEncoded("argument", input.Argument, _itest_OpArgument);

  internal static test_OpDirectiveEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpFragmentEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpFragmentObject>
{
  private readonly Encoder<Itest_OpDirectivesObject> _itest_OpDirectives = encoders.EncoderFor<Itest_OpDirectivesObject>();
  private readonly Encoder<Itest_TypeRef<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_TypeKind>>();
  public IGqlpValue Encode(Itest_OpFragmentObject input)
    => _itest_OpDirectives.Encode(input)
      .AddEncoded("type", input.Type, _itest_TypeRef);

  internal static test_OpFragmentEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgumentEncoder : IEncoder<Itest_OpArgumentObject>
{
  public IGqlpValue Encode(Itest_OpArgumentObject input)
    => new GqlpUnit();

  internal static test_OpArgumentEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgValueEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpArgValueObject>
{
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_OpArgValueObject input)
    => new GqlpUnit()
      .AddEncoded("variable", input.Variable, _itest_Name);

  internal static test_OpArgValueEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgListEncoder : IEncoder<Itest_OpArgListObject>
{
  public IGqlpValue Encode(Itest_OpArgListObject input)
    => new GqlpUnit();

  internal static test_OpArgListEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgMapEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpArgMapObject>
{
  private readonly Encoder<Itest_OpArgValue> _itest_OpArgValue = encoders.EncoderFor<Itest_OpArgValue>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_OpArgMapObject input)
    => new GqlpUnit()
      .AddEncoded("value", input.Value, _itest_OpArgValue)
      .AddEncoded("byVariable", input.ByVariable, _itest_Name);

  internal static test_OpArgMapEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpResultEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpResultObject>
{
  private readonly Encoder<Itest_TypeRef<test_SimpleKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_SimpleKind>>();
  private readonly Encoder<Itest_OpArgument> _itest_OpArgument = encoders.EncoderFor<Itest_OpArgument>();
  public IGqlpValue Encode(Itest_OpResultObject input)
    => new GqlpUnit()
      .AddEncoded("domain", input.Domain, _itest_TypeRef)
      .AddEncoded("argument", input.Argument, _itest_OpArgument);

  internal static test_OpResultEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_PathEncoder : IEncoder<Itest_Path>
{
  public IGqlpValue Encode(Itest_Path input)
    => input.Value!.Encode();

  internal static test_PathEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpSelectionEncoder : IEncoder<Itest_OpSelectionObject>
{
  public IGqlpValue Encode(Itest_OpSelectionObject input)
    => new GqlpUnit();

  internal static test_OpSelectionEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOpSelectionBaseEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestOpSelectionBaseObject>
{
  private readonly Encoder<Itest_OpDirective> _itest_OpDirective = encoders.EncoderFor<Itest_OpDirective>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  public IGqlpValue Encode(ItestOpSelectionBaseObject input)
    => new GqlpUnit()
      .AddList("directives", input.Directives, _itest_OpDirective)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers);

  internal static testOpSelectionBaseEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpFieldEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpFieldObject>
{
  private readonly Encoder<ItestOpSelectionBaseObject> _itestOpSelectionBase = encoders.EncoderFor<ItestOpSelectionBaseObject>();
  private readonly Encoder<Itest_OpArgument> _itest_OpArgument = encoders.EncoderFor<Itest_OpArgument>();
  public IGqlpValue Encode(Itest_OpFieldObject input)
    => _itestOpSelectionBase.Encode(input)
      .Add("name", input.Name.Encode())
      .AddIf(input.FieldAlias is not null, onTrue: t => t.Add("fieldAlias", input.FieldAlias!.Encode()))
      .AddEncoded("argument", input.Argument, _itest_OpArgument);

  internal static test_OpFieldEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpInlineEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpInlineObject>
{
  private readonly Encoder<ItestOpSelectionBaseObject> _itestOpSelectionBase = encoders.EncoderFor<ItestOpSelectionBaseObject>();
  private readonly Encoder<Itest_TypeRef<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_TypeKind>>();
  public IGqlpValue Encode(Itest_OpInlineObject input)
    => _itestOpSelectionBase.Encode(input)
      .AddEncoded("type", input.Type, _itest_TypeRef);

  internal static test_OpInlineEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpSpreadEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpSpreadObject>
{
  private readonly Encoder<ItestOpSelectionBaseObject> _itestOpSelectionBase = encoders.EncoderFor<ItestOpSelectionBaseObject>();
  public IGqlpValue Encode(Itest_OpSpreadObject input)
    => _itestOpSelectionBase.Encode(input)
      .Add("fragment", input.Fragment.Encode());

  internal static test_OpSpreadEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_SettingEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_SettingObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<GqlpValue> _gqlpValue = encoders.EncoderFor<GqlpValue>();
  public IGqlpValue Encode(Itest_SettingObject input)
    => _itest_Named.Encode(input)
      .AddEncoded("value", input.Value, _gqlpValue);

  internal static test_SettingEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeEncoder : IEncoder<Itest_TypeObject>
{
  public IGqlpValue Encode(Itest_TypeObject input)
    => new GqlpUnit();

  internal static test_TypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_BaseTypeEncoder<TTypeKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_BaseTypeObject<TTypeKind>>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<TTypeKind> _typeKind = encoders.EncoderFor<TTypeKind>();
  public IGqlpValue Encode(Itest_BaseTypeObject<TTypeKind> input)
    => _itest_Aliased.Encode(input)
      .AddEncoded("typeKind", input.TypeKind, _typeKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ChildTypeEncoder<TTypeKind,TParent>(
  IEncoderRepository encoders
) : IEncoder<Itest_ChildTypeObject<TTypeKind,TParent>>
{
  private readonly Encoder<Itest_BaseTypeObject<TTypeKind>> _itest_BaseType = encoders.EncoderFor<Itest_BaseTypeObject<TTypeKind>>();
  private readonly Encoder<TParent> _parent = encoders.EncoderFor<TParent>();
  public IGqlpValue Encode(Itest_ChildTypeObject<TTypeKind,TParent> input)
    => _itest_BaseType.Encode(input)
      .AddEncoded("parent", input.Parent, _parent);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ParentTypeEncoder<TTypeKind,TItem,TAllItem>(
  IEncoderRepository encoders
) : IEncoder<Itest_ParentTypeObject<TTypeKind,TItem,TAllItem>>
{
  private readonly Encoder<Itest_ChildTypeObject<TTypeKind, Itest_Named>> _itest_ChildType = encoders.EncoderFor<Itest_ChildTypeObject<TTypeKind, Itest_Named>>();
  private readonly Encoder<TItem> _item = encoders.EncoderFor<TItem>();
  private readonly Encoder<TAllItem> _allItem = encoders.EncoderFor<TAllItem>();
  public IGqlpValue Encode(Itest_ParentTypeObject<TTypeKind,TItem,TAllItem> input)
    => _itest_ChildType.Encode(input)
      .AddList("items", input.Items, _item)
      .AddList("allItems", input.AllItems, _allItem);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_SimpleKindEncoder : IEncoder<test_SimpleKind>
{
  public IGqlpValue Encode(test_SimpleKind input)
    => input.EncodeEnum("_SimpleKind");

  internal static test_SimpleKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeKindEncoder : IEncoder<test_TypeKind>
{
  public IGqlpValue Encode(test_TypeKind input)
    => input.EncodeEnum("_TypeKind");

  internal static test_TypeKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeRefEncoder<TTypeKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_TypeRefObject<TTypeKind>>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<TTypeKind> _typeKind = encoders.EncoderFor<TTypeKind>();
  public IGqlpValue Encode(Itest_TypeRefObject<TTypeKind> input)
    => _itest_Named.Encode(input)
      .AddEncoded("typeKind", input.TypeKind, _typeKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeSimpleEncoder : IEncoder<Itest_TypeSimpleObject>
{
  public IGqlpValue Encode(Itest_TypeSimpleObject input)
    => new GqlpUnit();

  internal static test_TypeSimpleEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CollectionsEncoder : IEncoder<Itest_CollectionsObject>
{
  public IGqlpValue Encode(Itest_CollectionsObject input)
    => new GqlpUnit();

  internal static test_CollectionsEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierKeyedEncoder<TModifierKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_ModifierKeyedObject<TModifierKind>>
{
  private readonly Encoder<Itest_ModifierObject<TModifierKind>> _itest_Modifier = encoders.EncoderFor<Itest_ModifierObject<TModifierKind>>();
  private readonly Encoder<Itest_TypeSimple> _itest_TypeSimple = encoders.EncoderFor<Itest_TypeSimple>();
  public IGqlpValue Encode(Itest_ModifierKeyedObject<TModifierKind> input)
    => _itest_Modifier.Encode(input)
      .AddEncoded("by", input.By, _itest_TypeSimple)
      .Add("isOptional", input.IsOptional.Encode());
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifiersEncoder : IEncoder<Itest_ModifiersObject>
{
  public IGqlpValue Encode(Itest_ModifiersObject input)
    => new GqlpUnit();

  internal static test_ModifiersEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierKindEncoder : IEncoder<test_ModifierKind>
{
  public IGqlpValue Encode(test_ModifierKind input)
    => input.EncodeEnum("_ModifierKind");

  internal static test_ModifierKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierEncoder<TModifierKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_ModifierObject<TModifierKind>>
{
  private readonly Encoder<TModifierKind> _modifierKind = encoders.EncoderFor<TModifierKind>();
  public IGqlpValue Encode(Itest_ModifierObject<TModifierKind> input)
    => new GqlpUnit()
      .AddEncoded("modifierKind", input.ModifierKind, _modifierKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainKindEncoder : IEncoder<test_DomainKind>
{
  public IGqlpValue Encode(test_DomainKind input)
    => input.EncodeEnum("_DomainKind");

  internal static test_DomainKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainRefEncoder<TDomainKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainRefObject<TDomainKind>>
{
  private readonly Encoder<Itest_TypeRefObject<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_TypeKind>>();
  private readonly Encoder<TDomainKind> _domainKind = encoders.EncoderFor<TDomainKind>();
  public IGqlpValue Encode(Itest_DomainRefObject<TDomainKind> input)
    => _itest_TypeRef.Encode(input)
      .AddEncoded("domainKind", input.DomainKind, _domainKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_BaseDomainEncoder<TDomainKind,TItem,TDomainItem>(
  IEncoderRepository encoders
) : IEncoder<Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem>>
{
  private readonly Encoder<Itest_ParentTypeObject<test_TypeKind, TItem, TDomainItem>> _itest_ParentType = encoders.EncoderFor<Itest_ParentTypeObject<test_TypeKind, TItem, TDomainItem>>();
  private readonly Encoder<TDomainKind> _domainKind = encoders.EncoderFor<TDomainKind>();
  public IGqlpValue Encode(Itest_BaseDomainObject<TDomainKind,TItem,TDomainItem> input)
    => _itest_ParentType.Encode(input)
      .AddEncoded("domainKind", input.DomainKind, _domainKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_BaseDomainItemEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_BaseDomainItemObject>
{
  private readonly Encoder<Itest_DescribedObject> _itest_Described = encoders.EncoderFor<Itest_DescribedObject>();
  public IGqlpValue Encode(Itest_BaseDomainItemObject input)
    => _itest_Described.Encode(input)
      .Add("exclude", input.Exclude.Encode());

  internal static test_BaseDomainItemEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainItemEncoder<TItem>(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainItemObject<TItem>>
{
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_DomainItemObject<TItem> input)
    => new GqlpUnit()
      .AddEncoded("domain", input.Domain, _itest_Name);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainValueEncoder<TDomainKind,TValue>(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainValueObject<TDomainKind,TValue>>
{
  private readonly Encoder<Itest_DomainRefObject<TDomainKind>> _itest_DomainRef = encoders.EncoderFor<Itest_DomainRefObject<TDomainKind>>();
  private readonly Encoder<TValue> _value = encoders.EncoderFor<TValue>();
  public IGqlpValue Encode(Itest_DomainValueObject<TDomainKind,TValue> input)
    => _itest_DomainRef.Encode(input)
      .AddEncoded("value", input.Value, _value);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_BasicValueEncoder : IEncoder<Itest_BasicValueObject>
{
  public IGqlpValue Encode(Itest_BasicValueObject input)
    => new GqlpUnit();

  internal static test_BasicValueEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainTrueFalseEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainTrueFalseObject>
{
  private readonly Encoder<Itest_BaseDomainItemObject> _itest_BaseDomainItem = encoders.EncoderFor<Itest_BaseDomainItemObject>();
  public IGqlpValue Encode(Itest_DomainTrueFalseObject input)
    => _itest_BaseDomainItem.Encode(input)
      .Add("value", input.Value.Encode());

  internal static test_DomainTrueFalseEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainItemTrueFalseEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainItemTrueFalseObject>
{
  private readonly Encoder<Itest_DomainItemObject<Itest_DomainTrueFalse>> _itest_DomainItem = encoders.EncoderFor<Itest_DomainItemObject<Itest_DomainTrueFalse>>();
  public IGqlpValue Encode(Itest_DomainItemTrueFalseObject input)
    => _itest_DomainItem.Encode(input);

  internal static test_DomainItemTrueFalseEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainLabelEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainLabelObject>
{
  private readonly Encoder<Itest_BaseDomainItemObject> _itest_BaseDomainItem = encoders.EncoderFor<Itest_BaseDomainItemObject>();
  private readonly Encoder<Itest_EnumValue> _itest_EnumValue = encoders.EncoderFor<Itest_EnumValue>();
  public IGqlpValue Encode(Itest_DomainLabelObject input)
    => _itest_BaseDomainItem.Encode(input)
      .AddEncoded("label", input.Label, _itest_EnumValue);

  internal static test_DomainLabelEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainItemLabelEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainItemLabelObject>
{
  private readonly Encoder<Itest_DomainItemObject<Itest_DomainLabel>> _itest_DomainItem = encoders.EncoderFor<Itest_DomainItemObject<Itest_DomainLabel>>();
  public IGqlpValue Encode(Itest_DomainItemLabelObject input)
    => _itest_DomainItem.Encode(input);

  internal static test_DomainItemLabelEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainRangeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainRangeObject>
{
  private readonly Encoder<Itest_BaseDomainItemObject> _itest_BaseDomainItem = encoders.EncoderFor<Itest_BaseDomainItemObject>();
  public IGqlpValue Encode(Itest_DomainRangeObject input)
    => _itest_BaseDomainItem.Encode(input)
      .AddIf(input.Lower is not null, onTrue: t => t.Add("lower", input.Lower!.Encode()))
      .AddIf(input.Upper is not null, onTrue: t => t.Add("upper", input.Upper!.Encode()));

  internal static test_DomainRangeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainItemRangeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainItemRangeObject>
{
  private readonly Encoder<Itest_DomainItemObject<Itest_DomainRange>> _itest_DomainItem = encoders.EncoderFor<Itest_DomainItemObject<Itest_DomainRange>>();
  public IGqlpValue Encode(Itest_DomainItemRangeObject input)
    => _itest_DomainItem.Encode(input);

  internal static test_DomainItemRangeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainRegexEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainRegexObject>
{
  private readonly Encoder<Itest_BaseDomainItemObject> _itest_BaseDomainItem = encoders.EncoderFor<Itest_BaseDomainItemObject>();
  public IGqlpValue Encode(Itest_DomainRegexObject input)
    => _itest_BaseDomainItem.Encode(input)
      .Add("pattern", input.Pattern.Encode());

  internal static test_DomainRegexEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainItemRegexEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DomainItemRegexObject>
{
  private readonly Encoder<Itest_DomainItemObject<Itest_DomainRegex>> _itest_DomainItem = encoders.EncoderFor<Itest_DomainItemObject<Itest_DomainRegex>>();
  public IGqlpValue Encode(Itest_DomainItemRegexObject input)
    => _itest_DomainItem.Encode(input);

  internal static test_DomainItemRegexEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_EnumLabelEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_EnumLabelObject>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_EnumLabelObject input)
    => _itest_Aliased.Encode(input)
      .AddEncoded("enumType", input.EnumType, _itest_Name);

  internal static test_EnumLabelEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_EnumValueEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_EnumValueObject>
{
  private readonly Encoder<Itest_TypeRefObject<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_TypeKind>>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_EnumValueObject input)
    => _itest_TypeRef.Encode(input)
      .AddEncoded("label", input.Label, _itest_Name);

  internal static test_EnumValueEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_UnionRefEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_UnionRefObject>
{
  private readonly Encoder<Itest_TypeRefObject<test_SimpleKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_SimpleKind>>();
  public IGqlpValue Encode(Itest_UnionRefObject input)
    => _itest_TypeRef.Encode(input);

  internal static test_UnionRefEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_UnionMemberEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_UnionMemberObject>
{
  private readonly Encoder<Itest_UnionRefObject> _itest_UnionRef = encoders.EncoderFor<Itest_UnionRefObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_UnionMemberObject input)
    => _itest_UnionRef.Encode(input)
      .AddEncoded("union", input.Union, _itest_Name);

  internal static test_UnionMemberEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjectKindEncoder : IEncoder<Itest_ObjectKind>
{
  public IGqlpValue Encode(Itest_ObjectKind input)
    => input.Value?.EncodeEnum("test_TypeKind")!;

  internal static test_ObjectKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeObjectEncoder<TObjectKind,TField>(
  IEncoderRepository encoders
) : IEncoder<Itest_TypeObjectObject<TObjectKind,TField>>
{
  private readonly Encoder<Itest_ChildTypeObject<TObjectKind, Itest_ObjBase>> _itest_ChildType = encoders.EncoderFor<Itest_ChildTypeObject<TObjectKind, Itest_ObjBase>>();
  private readonly Encoder<Itest_ObjTypeParam> _itest_ObjTypeParam = encoders.EncoderFor<Itest_ObjTypeParam>();
  private readonly Encoder<TField> _field = encoders.EncoderFor<TField>();
  private readonly Encoder<Itest_ObjAlternate> _itest_ObjAlternate = encoders.EncoderFor<Itest_ObjAlternate>();
  private readonly Encoder<Itest_ObjectFor<TField>> _itest_ObjectFor = encoders.EncoderFor<Itest_ObjectFor<TField>>();
  private readonly Encoder<Itest_ObjectFor<Itest_ObjAlternate>> _itest_ObjectFor2 = encoders.EncoderFor<Itest_ObjectFor<Itest_ObjAlternate>>();
  public IGqlpValue Encode(Itest_TypeObjectObject<TObjectKind,TField> input)
    => _itest_ChildType.Encode(input)
      .AddList("typeParams", input.TypeParams, _itest_ObjTypeParam)
      .AddList("fields", input.Fields, _field)
      .AddList("alternates", input.Alternates, _itest_ObjAlternate)
      .AddList("allFields", input.AllFields, _itest_ObjectFor)
      .AddList("allAlternates", input.AllAlternates, _itest_ObjectFor2);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjTypeParamEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjTypeParamObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_TypeRef<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<test_TypeKind>>();
  public IGqlpValue Encode(Itest_ObjTypeParamObject input)
    => _itest_Named.Encode(input)
      .AddEncoded("constraint", input.Constraint, _itest_TypeRef);

  internal static test_ObjTypeParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjBaseEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjBaseObject>
{
  private readonly Encoder<Itest_NamedObject> _itest_Named = encoders.EncoderFor<Itest_NamedObject>();
  private readonly Encoder<Itest_ObjTypeArg> _itest_ObjTypeArg = encoders.EncoderFor<Itest_ObjTypeArg>();
  public IGqlpValue Encode(Itest_ObjBaseObject input)
    => _itest_Named.Encode(input)
      .AddList("typeArgs", input.TypeArgs, _itest_ObjTypeArg);

  internal static test_ObjBaseEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjTypeArgEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjTypeArgObject>
{
  private readonly Encoder<Itest_TypeRefObject<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_TypeKind>>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_ObjTypeArgObject input)
    => _itest_TypeRef.Encode(input)
      .AddEncoded("label", input.Label, _itest_Name);

  internal static test_ObjTypeArgEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeParamEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_TypeParamObject>
{
  private readonly Encoder<Itest_DescribedObject> _itest_Described = encoders.EncoderFor<Itest_DescribedObject>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_TypeParamObject input)
    => _itest_Described.Encode(input)
      .AddEncoded("typeParam", input.TypeParam, _itest_Name);

  internal static test_TypeParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjAlternateEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjAlternateObject>
{
  private readonly Encoder<Itest_ObjBase> _itest_ObjBase = encoders.EncoderFor<Itest_ObjBase>();
  private readonly Encoder<Itest_Collections> _itest_Collections = encoders.EncoderFor<Itest_Collections>();
  public IGqlpValue Encode(Itest_ObjAlternateObject input)
    => new GqlpUnit()
      .AddEncoded("type", input.Type, _itest_ObjBase)
      .AddList("collections", input.Collections, _itest_Collections);

  internal static test_ObjAlternateEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjAlternateEnumEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjAlternateEnumObject>
{
  private readonly Encoder<Itest_TypeRefObject<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_TypeKind>>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_ObjAlternateEnumObject input)
    => _itest_TypeRef.Encode(input)
      .AddEncoded("label", input.Label, _itest_Name);

  internal static test_ObjAlternateEnumEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjectForEncoder<TFor>(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjectForObject<TFor>>
{
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_ObjectForObject<TFor> input)
    => new GqlpUnit()
      .AddEncoded("objectType", input.ObjectType, _itest_Name);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjFieldEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjFieldObject<TType>>
{
  private readonly Encoder<Itest_AliasedObject> _itest_Aliased = encoders.EncoderFor<Itest_AliasedObject>();
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(Itest_ObjFieldObject<TType> input)
    => _itest_Aliased.Encode(input)
      .AddEncoded("type", input.Type, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjFieldTypeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjFieldTypeObject>
{
  private readonly Encoder<Itest_ObjBaseObject> _itest_ObjBase = encoders.EncoderFor<Itest_ObjBaseObject>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  public IGqlpValue Encode(Itest_ObjFieldTypeObject input)
    => _itest_ObjBase.Encode(input)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers);

  internal static test_ObjFieldTypeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjFieldEnumEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_ObjFieldEnumObject>
{
  private readonly Encoder<Itest_TypeRefObject<test_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRefObject<test_TypeKind>>();
  private readonly Encoder<Itest_Name> _itest_Name = encoders.EncoderFor<Itest_Name>();
  public IGqlpValue Encode(Itest_ObjFieldEnumObject input)
    => _itest_TypeRef.Encode(input)
      .AddEncoded("label", input.Label, _itest_Name);

  internal static test_ObjFieldEnumEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ForParamEncoder<TType> : IEncoder<Itest_ForParamObject<TType>>
{
  public IGqlpValue Encode(Itest_ForParamObject<TType> input)
    => new GqlpUnit();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DualFieldEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_DualFieldObject>
{
  private readonly Encoder<Itest_ObjFieldObject<Itest_ObjFieldType>> _itest_ObjField = encoders.EncoderFor<Itest_ObjFieldObject<Itest_ObjFieldType>>();
  public IGqlpValue Encode(Itest_DualFieldObject input)
    => _itest_ObjField.Encode(input);

  internal static test_DualFieldEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_InputFieldEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_InputFieldObject>
{
  private readonly Encoder<Itest_ObjFieldObject<Itest_InputFieldType>> _itest_ObjField = encoders.EncoderFor<Itest_ObjFieldObject<Itest_InputFieldType>>();
  public IGqlpValue Encode(Itest_InputFieldObject input)
    => _itest_ObjField.Encode(input);

  internal static test_InputFieldEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_InputFieldTypeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_InputFieldTypeObject>
{
  private readonly Encoder<Itest_ObjFieldTypeObject> _itest_ObjFieldType = encoders.EncoderFor<Itest_ObjFieldTypeObject>();
  private readonly Encoder<GqlpValue> _gqlpValue = encoders.EncoderFor<GqlpValue>();
  public IGqlpValue Encode(Itest_InputFieldTypeObject input)
    => _itest_ObjFieldType.Encode(input)
      .AddEncoded("defaultValue", input.DefaultValue, _gqlpValue);

  internal static test_InputFieldTypeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OutputFieldEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OutputFieldObject>
{
  private readonly Encoder<Itest_ObjFieldObject<Itest_ObjFieldType>> _itest_ObjField = encoders.EncoderFor<Itest_ObjFieldObject<Itest_ObjFieldType>>();
  public IGqlpValue Encode(Itest_OutputFieldObject input)
    => _itest_ObjField.Encode(input);

  internal static test_OutputFieldEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OutputFieldTypeEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OutputFieldTypeObject>
{
  private readonly Encoder<Itest_ObjFieldTypeObject> _itest_ObjFieldType = encoders.EncoderFor<Itest_ObjFieldTypeObject>();
  private readonly Encoder<Itest_InputFieldType> _itest_InputFieldType = encoders.EncoderFor<Itest_InputFieldType>();
  public IGqlpValue Encode(Itest_OutputFieldTypeObject input)
    => _itest_ObjFieldType.Encode(input)
      .AddEncoded("parameter", input.Parameter, _itest_InputFieldType);

  internal static test_OutputFieldTypeEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_IntrospectionEncoders
{
  public static IEncoderRepositoryBuilder Addtest_IntrospectionEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<Itest_SchemaObject>(test_SchemaEncoder.Factory)
      .AddEncoder<Itest_Name>(test_NameEncoder.Factory)
      .AddEncoder<Itest_FilterObject>(test_FilterEncoder.Factory)
      .AddEncoder<Itest_NameFilter>(test_NameFilterEncoder.Factory)
      .AddEncoder<Itest_CategoryFilterObject>(test_CategoryFilterEncoder.Factory)
      .AddEncoder<Itest_TypeFilterObject>(test_TypeFilterEncoder.Factory)
      .AddEncoder<Itest_AliasedObject>(test_AliasedEncoder.Factory)
      .AddEncoder<Itest_NamedObject>(test_NamedEncoder.Factory)
      .AddEncoder<Itest_DescribedObject>(test_DescribedEncoder.Factory)
      .AddEncoder<Itest_AndTypeObject>(test_AndTypeEncoder.Factory)
      .AddEncoder<Itest_CategoriesObject>(test_CategoriesEncoder.Factory)
      .AddEncoder<Itest_CategoryObject>(test_CategoryEncoder.Factory)
      .AddEncoder<test_Resolution>(test_ResolutionEncoder.Factory)
      .AddEncoder<Itest_DirectivesObject>(test_DirectivesEncoder.Factory)
      .AddEncoder<Itest_DirectiveObject>(test_DirectiveEncoder.Factory)
      .AddEncoder<test_Location>(test_LocationEncoder.Factory)
      .AddEncoder<Itest_OperationsObject>(test_OperationsEncoder.Factory)
      .AddEncoder<Itest_OpDirectivesObject>(test_OpDirectivesEncoder.Factory)
      .AddEncoder<Itest_OperationObject>(test_OperationEncoder.Factory)
      .AddEncoder<Itest_OpVariableObject>(test_OpVariableEncoder.Factory)
      .AddEncoder<Itest_OpDirectiveObject>(test_OpDirectiveEncoder.Factory)
      .AddEncoder<Itest_OpFragmentObject>(test_OpFragmentEncoder.Factory)
      .AddEncoder<Itest_OpArgumentObject>(test_OpArgumentEncoder.Factory)
      .AddEncoder<Itest_OpArgValueObject>(test_OpArgValueEncoder.Factory)
      .AddEncoder<Itest_OpArgListObject>(test_OpArgListEncoder.Factory)
      .AddEncoder<Itest_OpArgMapObject>(test_OpArgMapEncoder.Factory)
      .AddEncoder<Itest_OpResultObject>(test_OpResultEncoder.Factory)
      .AddEncoder<Itest_Path>(test_PathEncoder.Factory)
      .AddEncoder<Itest_OpSelectionObject>(test_OpSelectionEncoder.Factory)
      .AddEncoder<ItestOpSelectionBaseObject>(testOpSelectionBaseEncoder.Factory)
      .AddEncoder<Itest_OpFieldObject>(test_OpFieldEncoder.Factory)
      .AddEncoder<Itest_OpInlineObject>(test_OpInlineEncoder.Factory)
      .AddEncoder<Itest_OpSpreadObject>(test_OpSpreadEncoder.Factory)
      .AddEncoder<Itest_SettingObject>(test_SettingEncoder.Factory)
      .AddEncoder<Itest_TypeObject>(test_TypeEncoder.Factory)
      .AddEncoder<test_SimpleKind>(test_SimpleKindEncoder.Factory)
      .AddEncoder<test_TypeKind>(test_TypeKindEncoder.Factory)
      .AddEncoder<Itest_TypeSimpleObject>(test_TypeSimpleEncoder.Factory)
      .AddEncoder<Itest_CollectionsObject>(test_CollectionsEncoder.Factory)
      .AddEncoder<Itest_ModifiersObject>(test_ModifiersEncoder.Factory)
      .AddEncoder<test_ModifierKind>(test_ModifierKindEncoder.Factory)
      .AddEncoder<test_DomainKind>(test_DomainKindEncoder.Factory)
      .AddEncoder<Itest_BaseDomainItemObject>(test_BaseDomainItemEncoder.Factory)
      .AddEncoder<Itest_BasicValueObject>(test_BasicValueEncoder.Factory)
      .AddEncoder<Itest_DomainTrueFalseObject>(test_DomainTrueFalseEncoder.Factory)
      .AddEncoder<Itest_DomainItemTrueFalseObject>(test_DomainItemTrueFalseEncoder.Factory)
      .AddEncoder<Itest_DomainLabelObject>(test_DomainLabelEncoder.Factory)
      .AddEncoder<Itest_DomainItemLabelObject>(test_DomainItemLabelEncoder.Factory)
      .AddEncoder<Itest_DomainRangeObject>(test_DomainRangeEncoder.Factory)
      .AddEncoder<Itest_DomainItemRangeObject>(test_DomainItemRangeEncoder.Factory)
      .AddEncoder<Itest_DomainRegexObject>(test_DomainRegexEncoder.Factory)
      .AddEncoder<Itest_DomainItemRegexObject>(test_DomainItemRegexEncoder.Factory)
      .AddEncoder<Itest_EnumLabelObject>(test_EnumLabelEncoder.Factory)
      .AddEncoder<Itest_EnumValueObject>(test_EnumValueEncoder.Factory)
      .AddEncoder<Itest_UnionRefObject>(test_UnionRefEncoder.Factory)
      .AddEncoder<Itest_UnionMemberObject>(test_UnionMemberEncoder.Factory)
      .AddEncoder<Itest_ObjectKind>(test_ObjectKindEncoder.Factory)
      .AddEncoder<Itest_ObjTypeParamObject>(test_ObjTypeParamEncoder.Factory)
      .AddEncoder<Itest_ObjBaseObject>(test_ObjBaseEncoder.Factory)
      .AddEncoder<Itest_ObjTypeArgObject>(test_ObjTypeArgEncoder.Factory)
      .AddEncoder<Itest_TypeParamObject>(test_TypeParamEncoder.Factory)
      .AddEncoder<Itest_ObjAlternateObject>(test_ObjAlternateEncoder.Factory)
      .AddEncoder<Itest_ObjAlternateEnumObject>(test_ObjAlternateEnumEncoder.Factory)
      .AddEncoder<Itest_ObjFieldTypeObject>(test_ObjFieldTypeEncoder.Factory)
      .AddEncoder<Itest_ObjFieldEnumObject>(test_ObjFieldEnumEncoder.Factory)
      .AddEncoder<Itest_DualFieldObject>(test_DualFieldEncoder.Factory)
      .AddEncoder<Itest_InputFieldObject>(test_InputFieldEncoder.Factory)
      .AddEncoder<Itest_InputFieldTypeObject>(test_InputFieldTypeEncoder.Factory)
      .AddEncoder<Itest_OutputFieldObject>(test_OutputFieldEncoder.Factory)
      .AddEncoder<Itest_OutputFieldTypeObject>(test_OutputFieldTypeEncoder.Factory);
}
