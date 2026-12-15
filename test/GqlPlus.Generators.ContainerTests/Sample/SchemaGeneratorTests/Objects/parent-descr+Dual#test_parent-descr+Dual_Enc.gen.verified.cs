//HintName: test_parent-descr+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}parent-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDescrDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntDescrDualObject>
{
  private readonly Encoder<ItestRefPrntDescrDualObject> _itestRefPrntDescrDual = encoders.EncoderFor<ItestRefPrntDescrDualObject>();
  public IGqlpValue Encode(ItestPrntDescrDualObject input)
    => _itestRefPrntDescrDual.Encode(input);

  internal static testPrntDescrDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDescrDualEncoder : IEncoder<ItestRefPrntDescrDualObject>
{
  public IGqlpValue Encode(ItestRefPrntDescrDualObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntDescrDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_descr_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_descr_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntDescrDualObject>(testPrntDescrDualEncoder.Factory)
      .AddEncoder<ItestRefPrntDescrDualObject>(testRefPrntDescrDualEncoder.Factory);
}
