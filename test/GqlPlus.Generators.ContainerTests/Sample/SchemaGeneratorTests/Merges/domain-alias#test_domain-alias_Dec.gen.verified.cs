//HintName: test_domain-alias_Dec.gen.cs
// Generated from {CurrentDirectory}domain-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnAliasDecoder : NullDecoder<ItestDmnAlias>
{

  internal static testDmnAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_aliasDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_aliasDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnAlias>(testDmnAliasDecoder.Factory);
}
