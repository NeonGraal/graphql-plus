//HintName: test_parent-alt+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}parent-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntAltDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntAltDualObject>
{
  private readonly Encoder<ItestRefPrntAltDualObject> _itestRefPrntAltDual = encoders.EncoderFor<ItestRefPrntAltDualObject>();
  public IGqlpValue Encode(ItestPrntAltDualObject input)
    => _itestRefPrntAltDual.Encode(input);

  internal static testPrntAltDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntAltDualEncoder : IEncoder<ItestRefPrntAltDualObject>
{
  public IGqlpValue Encode(ItestRefPrntAltDualObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntAltDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_alt_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_alt_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntAltDualObject>(testPrntAltDualEncoder.Factory)
      .AddEncoder<ItestRefPrntAltDualObject>(testRefPrntAltDualEncoder.Factory);
}
