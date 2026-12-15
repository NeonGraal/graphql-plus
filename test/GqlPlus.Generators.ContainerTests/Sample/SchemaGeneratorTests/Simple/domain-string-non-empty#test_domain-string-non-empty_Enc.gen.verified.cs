//HintName: test_domain-string-non-empty_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string-non-empty.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_non_empty;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrNonEmptyEncoder : IEncoder<ItestDmnStrNonEmpty>
{
  public IGqlpValue Encode(ItestDmnStrNonEmpty input)
    => input.Value!.Encode();

  internal static testDmnStrNonEmptyEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnStrNonEmptyEncoder : IEncoder<ItestRegexDmnStrNonEmpty>
{
  public IGqlpValue Encode(ItestRegexDmnStrNonEmpty input)
    => input.Value!.Encode();

  internal static testRegexDmnStrNonEmptyEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_non_emptyEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_string_non_emptyEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStrNonEmpty>(testDmnStrNonEmptyEncoder.Factory)
      .AddEncoder<ItestRegexDmnStrNonEmpty>(testRegexDmnStrNonEmptyEncoder.Factory);
}
