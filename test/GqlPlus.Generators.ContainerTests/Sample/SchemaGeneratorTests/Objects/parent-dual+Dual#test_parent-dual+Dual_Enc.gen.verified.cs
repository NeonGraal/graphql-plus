//HintName: test_parent-dual+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDualDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntDualDualObject>
{
  private readonly Encoder<ItestRefPrntDualDualObject> _itestRefPrntDualDual = encoders.EncoderFor<ItestRefPrntDualDualObject>();
  public IGqlpValue Encode(ItestPrntDualDualObject input)
    => _itestRefPrntDualDual.Encode(input);

  internal static testPrntDualDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDualDualEncoder : IEncoder<ItestRefPrntDualDualObject>
{
  public IGqlpValue Encode(ItestRefPrntDualDualObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntDualDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_dual_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_dual_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntDualDualObject>(testPrntDualDualEncoder.Factory)
      .AddEncoder<ItestRefPrntDualDualObject>(testRefPrntDualDualEncoder.Factory);
}
