//HintName: test_alt-dual+Output_Dec.gen.cs
// Generated from {CurrentDirectory}alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualAltDualOutpDecoder : NullDecoder<ItestObjDualAltDualOutpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testObjDualAltDualOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_dual_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_dual_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjDualAltDualOutpObject>(testObjDualAltDualOutpDecoder.Factory);
}
