//HintName: test_parent-dual+Output_Dec.gen.cs
// Generated from {CurrentDirectory}parent-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDualOutpDecoder : NullDecoder<ItestRefPrntDualOutpObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testRefPrntDualOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_dual_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_parent_dual_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestRefPrntDualOutpObject>(testRefPrntDualOutpDecoder.Factory);
}
