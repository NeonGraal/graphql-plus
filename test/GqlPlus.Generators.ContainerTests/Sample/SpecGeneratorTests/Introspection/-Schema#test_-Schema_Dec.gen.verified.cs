//HintName: test_-Schema_Dec.gen.cs
// Generated from {CurrentDirectory}-Schema.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Schema;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NameDecoder : NullDecoder<Itest_Name>
{

  internal static test_NameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_FilterDecoder : NullDecoder<Itest_FilterObject>
{
  public ICollection<Itest_NameFilter> Names { get; set; } = default!;
  public bool? MatchAliases { get; set; } = default!;
  public ICollection<Itest_NameFilter> Aliases { get; set; } = default!;
  public bool? ReturnByAlias { get; set; } = default!;
  public bool? ReturnReferencedTypes { get; set; } = default!;

  internal static test_FilterDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NameFilterDecoder : NullDecoder<Itest_NameFilter>
{

  internal static test_NameFilterDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CategoryFilterDecoder : NullDecoder<Itest_CategoryFilterObject>
{
  public ICollection<Itest_Resolution> Resolutions { get; set; } = default!;

  internal static test_CategoryFilterDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_TypeFilterDecoder : NullDecoder<Itest_TypeFilterObject>
{
  public ICollection<Itest_TypeKind> Kinds { get; set; } = default!;

  internal static test_TypeFilterDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_AliasedDecoder : NullDecoder<Itest_AliasedObject>
{
  public ICollection<Itest_Name> Aliases { get; set; } = default!;

  internal static test_AliasedDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_NamedDecoder : NullDecoder<Itest_NamedObject>
{
  public Itest_Name Name { get; set; } = default!;

  internal static test_NamedDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DescribedDecoder : NullDecoder<Itest_DescribedObject>
{
  public ICollection<string> Description { get; set; } = default!;

  internal static test_DescribedDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test__SchemaDecoders
{
  public static IDecoderRepositoryBuilder Addtest__SchemaDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<Itest_Name>(test_NameDecoder.Factory)
      .AddDecoder<Itest_FilterObject>(test_FilterDecoder.Factory)
      .AddDecoder<Itest_NameFilter>(test_NameFilterDecoder.Factory)
      .AddDecoder<Itest_CategoryFilterObject>(test_CategoryFilterDecoder.Factory)
      .AddDecoder<Itest_TypeFilterObject>(test_TypeFilterDecoder.Factory)
      .AddDecoder<Itest_AliasedObject>(test_AliasedDecoder.Factory)
      .AddDecoder<Itest_NamedObject>(test_NamedDecoder.Factory)
      .AddDecoder<Itest_DescribedObject>(test_DescribedDecoder.Factory);
}
