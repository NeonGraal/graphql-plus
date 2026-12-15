//HintName: test_enum-value-alias_Dec.gen.cs
// Generated from {CurrentDirectory}enum-value-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_value_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumValueAliasDecoder : NullDecoder<testEnumValueAlias>
{
  public string enumValueAlias { get; set; } = default!;
  public string val1 { get; set; } = default!;
  public string val2 { get; set; } = default!;

  internal static testEnumValueAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_value_aliasDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_value_aliasDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumValueAlias>(testEnumValueAliasDecoder.Factory);
}
