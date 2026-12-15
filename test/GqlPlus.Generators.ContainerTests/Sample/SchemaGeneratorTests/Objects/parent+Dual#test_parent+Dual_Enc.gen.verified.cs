//HintName: test_parent+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntDualObject>
{
  private readonly Encoder<ItestRefPrntDualObject> _itestRefPrntDual = encoders.EncoderFor<ItestRefPrntDualObject>();
  public IGqlpValue Encode(ItestPrntDualObject input)
    => _itestRefPrntDual.Encode(input);

  internal static testPrntDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDualEncoder : IEncoder<ItestRefPrntDualObject>
{
  public IGqlpValue Encode(ItestRefPrntDualObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntDualObject>(testPrntDualEncoder.Factory)
      .AddEncoder<ItestRefPrntDualObject>(testRefPrntDualEncoder.Factory);
}
