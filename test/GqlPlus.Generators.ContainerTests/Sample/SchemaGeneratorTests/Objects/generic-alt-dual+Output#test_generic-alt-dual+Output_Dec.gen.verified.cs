//HintName: test_generic-alt-dual+Output_Dec.gen.cs
// Generated from {CurrentDirectory}generic-alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcAltDualOutpDecoder : NullDecoder<ItestAltGnrcAltDualOutpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcAltDualOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_dual_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_alt_dual_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltGnrcAltDualOutpObject>(testAltGnrcAltDualOutpDecoder.Factory);
}
