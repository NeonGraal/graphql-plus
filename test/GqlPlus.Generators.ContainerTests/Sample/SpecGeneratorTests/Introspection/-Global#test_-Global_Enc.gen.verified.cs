//HintName: test_-Global_Enc.gen.cs
// Generated from {CurrentDirectory}-Global.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Global;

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
  private readonly Encoder<Itest_TypeRef<Itest_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<Itest_TypeKind>>();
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
  private readonly Encoder<Itest_TypeRef<Itest_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<Itest_TypeKind>>();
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
  private readonly Encoder<Itest_TypeRef<Itest_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<Itest_TypeKind>>();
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
  private readonly Encoder<Itest_TypeRef<Itest_SimpleKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<Itest_SimpleKind>>();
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
  private readonly Encoder<Itest_TypeRef<Itest_TypeKind>> _itest_TypeRef = encoders.EncoderFor<Itest_TypeRef<Itest_TypeKind>>();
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
public static class test__GlobalEncoders
{
  public static IEncoderRepositoryBuilder Addtest__GlobalEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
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
      .AddEncoder<Itest_SettingObject>(test_SettingEncoder.Factory);
}
