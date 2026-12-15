//HintName: test_Common_Enc.gen.cs
// Generated from {CurrentDirectory}Common.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Common;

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
public static class test_CommonEncoders
{
  public static IEncoderRepositoryBuilder Addtest_CommonEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<Itest_TypeObject>(test_TypeEncoder.Factory)
      .AddEncoder<test_SimpleKind>(test_SimpleKindEncoder.Factory)
      .AddEncoder<test_TypeKind>(test_TypeKindEncoder.Factory)
      .AddEncoder<Itest_TypeSimpleObject>(test_TypeSimpleEncoder.Factory);
}
