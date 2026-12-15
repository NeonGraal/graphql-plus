//HintName: test_parent+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDualDecoder : NullDecoder<ItestPrntDualObject>
{

  internal static testPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDualDecoder : NullDecoder<ItestRefPrntDualObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testRefPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_parent_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestPrntDualObject>(testPrntDualDecoder.Factory)
      .AddDecoder<ItestRefPrntDualObject>(testRefPrntDualDecoder.Factory);
}
