//HintName: test_domain-bool-parent_Enc.gen.cs
// Generated from {CurrentDirectory}domain-bool-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_bool_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolPrntEncoder : IEncoder<ItestDmnBoolPrnt>
{
  public IGqlpValue Encode(ItestDmnBoolPrnt input)
    => input.Value!.Encode();

  internal static testDmnBoolPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnBoolPrntEncoder : IEncoder<ItestPrntDmnBoolPrnt>
{
  public IGqlpValue Encode(ItestPrntDmnBoolPrnt input)
    => input.Value!.Encode();

  internal static testPrntDmnBoolPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_bool_parentEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_bool_parentEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnBoolPrnt>(testDmnBoolPrntEncoder.Factory)
      .AddEncoder<ItestPrntDmnBoolPrnt>(testPrntDmnBoolPrntEncoder.Factory);
}
