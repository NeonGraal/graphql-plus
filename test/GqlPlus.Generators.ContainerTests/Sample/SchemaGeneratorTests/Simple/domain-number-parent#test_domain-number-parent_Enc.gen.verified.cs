//HintName: test_domain-number-parent_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrPrntEncoder : IEncoder<ItestDmnNmbrPrnt>
{
  public IGqlpValue Encode(ItestDmnNmbrPrnt input)
    => input.Value!.Encode();

  internal static testDmnNmbrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnNmbrPrntEncoder : IEncoder<ItestPrntDmnNmbrPrnt>
{
  public IGqlpValue Encode(ItestPrntDmnNmbrPrnt input)
    => input.Value!.Encode();

  internal static testPrntDmnNmbrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnNmbrPrntEncoder : IEncoder<ItestRegexDmnNmbrPrnt>
{
  public IGqlpValue Encode(ItestRegexDmnNmbrPrnt input)
    => input.Value!.Encode();

  internal static testRegexDmnNmbrPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_parentEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_parentEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrPrnt>(testDmnNmbrPrntEncoder.Factory)
      .AddEncoder<ItestPrntDmnNmbrPrnt>(testPrntDmnNmbrPrntEncoder.Factory)
      .AddEncoder<ItestRegexDmnNmbrPrnt>(testRegexDmnNmbrPrntEncoder.Factory);
}
