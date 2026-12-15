//HintName: test_parent+Output_Enc.gen.cs
// Generated from {CurrentDirectory}parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntOutpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntOutpObject>
{
  private readonly Encoder<ItestRefPrntOutpObject> _itestRefPrntOutp = encoders.EncoderFor<ItestRefPrntOutpObject>();
  public IGqlpValue Encode(ItestPrntOutpObject input)
    => _itestRefPrntOutp.Encode(input);

  internal static testPrntOutpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntOutpEncoder : IEncoder<ItestRefPrntOutpObject>
{
  public IGqlpValue Encode(ItestRefPrntOutpObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntOutpObject>(testPrntOutpEncoder.Factory)
      .AddEncoder<ItestRefPrntOutpObject>(testRefPrntOutpEncoder.Factory);
}
