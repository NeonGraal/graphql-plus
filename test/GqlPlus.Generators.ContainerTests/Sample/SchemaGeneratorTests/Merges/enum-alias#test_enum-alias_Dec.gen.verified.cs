//HintName: test_enum-alias_Dec.gen.cs
// Generated from {CurrentDirectory}enum-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAliasDecoder : NullDecoder<testEnumAlias>
{
  public string enumAlias { get; set; } = default!;

  internal static testEnumAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_aliasDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_aliasDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumAlias>(testEnumAliasDecoder.Factory);
}
