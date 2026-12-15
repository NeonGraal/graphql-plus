//HintName: test_domain-alias_Enc.gen.cs
// Generated from {CurrentDirectory}domain-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnAliasEncoder : IEncoder<ItestDmnAlias>
{
  public IGqlpValue Encode(ItestDmnAlias input)
    => input.Value!.Encode();

  internal static testDmnAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_aliasEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_aliasEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnAlias>(testDmnAliasEncoder.Factory);
}
