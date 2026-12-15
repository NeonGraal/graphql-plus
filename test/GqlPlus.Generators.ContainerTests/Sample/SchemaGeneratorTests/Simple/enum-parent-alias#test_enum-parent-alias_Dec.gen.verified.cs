//HintName: test_enum-parent-alias_Dec.gen.cs
// Generated from {CurrentDirectory}enum-parent-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntAliasDecoder : NullDecoder<testEnumPrntAlias>
{
  public string prnt_enumPrntAlias { get; set; } = default!;
  public string val_enumPrntAlias { get; set; } = default!;
  public string prnt_enumPrntAlias { get; set; } = default!;
  public string enumPrntAlias { get; set; } = default!;

  internal static testEnumPrntAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntAliasDecoder : NullDecoder<testPrntEnumPrntAlias>
{
  public string prnt_enumPrntAlias { get; set; } = default!;

  internal static testPrntEnumPrntAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parent_aliasDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_parent_aliasDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumPrntAlias>(testEnumPrntAliasDecoder.Factory)
      .AddDecoder<testPrntEnumPrntAlias>(testPrntEnumPrntAliasDecoder.Factory);
}
