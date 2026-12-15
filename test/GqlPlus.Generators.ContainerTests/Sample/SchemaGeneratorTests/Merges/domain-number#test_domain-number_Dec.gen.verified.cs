//HintName: test_domain-number_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDecoder : NullDecoder<ItestDmnNmbr>
{

  internal static testDmnNmbrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_numberDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_numberDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbr>(testDmnNmbrDecoder.Factory);
}
