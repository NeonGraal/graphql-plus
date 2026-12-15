//HintName: test_alt-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDualInpDecoder : NullDecoder<ItestAltDualInpObject>
{

  internal static testAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualAltDualInpDecoder : NullDecoder<ItestObjDualAltDualInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testObjDualAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltDualInpObject>(testAltDualInpDecoder.Factory)
      .AddDecoder<ItestObjDualAltDualInpObject>(testObjDualAltDualInpDecoder.Factory);
}
