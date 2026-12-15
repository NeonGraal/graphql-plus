//HintName: test_domain-string-parent_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrPrntEncoder : IEncoder<ItestDmnStrPrnt>
{
  public IGqlpValue Encode(ItestDmnStrPrnt input)
    => input.Value!.Encode();

  internal static testDmnStrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnStrPrntEncoder : IEncoder<ItestPrntDmnStrPrnt>
{
  public IGqlpValue Encode(ItestPrntDmnStrPrnt input)
    => input.Value!.Encode();

  internal static testPrntDmnStrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnStrPrntEncoder : IEncoder<ItestRegexDmnStrPrnt>
{
  public IGqlpValue Encode(ItestRegexDmnStrPrnt input)
    => input.Value!.Encode();

  internal static testRegexDmnStrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_parentEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_string_parentEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStrPrnt>(testDmnStrPrntEncoder.Factory)
      .AddEncoder<ItestPrntDmnStrPrnt>(testPrntDmnStrPrntEncoder.Factory)
      .AddEncoder<ItestRegexDmnStrPrnt>(testRegexDmnStrPrntEncoder.Factory);
}
