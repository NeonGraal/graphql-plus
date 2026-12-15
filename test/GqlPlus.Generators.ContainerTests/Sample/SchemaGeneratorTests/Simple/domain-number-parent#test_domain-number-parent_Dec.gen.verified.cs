//HintName: test_domain-number-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrPrntDecoder : NullDecoder<ItestDmnNmbrPrnt>
{

  internal static testDmnNmbrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnNmbrPrntDecoder : NullDecoder<ItestPrntDmnNmbrPrnt>
{

  internal static testPrntDmnNmbrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnNmbrPrntDecoder : NullDecoder<ItestRegexDmnNmbrPrnt>
{

  internal static testRegexDmnNmbrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_number_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbrPrnt>(testDmnNmbrPrntDecoder.Factory)
      .AddDecoder<ItestPrntDmnNmbrPrnt>(testPrntDmnNmbrPrntDecoder.Factory)
      .AddDecoder<ItestRegexDmnNmbrPrnt>(testRegexDmnNmbrPrntDecoder.Factory);
}
