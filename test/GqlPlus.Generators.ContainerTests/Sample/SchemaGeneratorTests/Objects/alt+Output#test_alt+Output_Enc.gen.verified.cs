//HintName: test_alt+Output_Enc.gen.cs
// Generated from {CurrentDirectory}alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltOutpEncoder : IEncoder<ItestAltOutpObject>
{
  public IGqlpValue Encode(ItestAltOutpObject input)
    => new GqlpUnit();

  internal static testAltOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltOutpEncoder : IEncoder<ItestAltAltOutpObject>
{
  public IGqlpValue Encode(ItestAltAltOutpObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltOutpObject>(testAltOutpEncoder.Factory)
      .AddEncoder<ItestAltAltOutpObject>(testAltAltOutpEncoder.Factory);
}
