//HintName: test_operation-selection-spread_Enc.gen.cs
// Generated from {CurrentDirectory}operation-selection-spread.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection_spread;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCatOprSlctSprdEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestCatOprSlctSprdObject>
{
  private readonly Encoder<ItestAddrOprSlctSprd> _itestAddrOprSlctSprd = encoders.EncoderFor<ItestAddrOprSlctSprd>();
  public IGqlpValue Encode(ItestCatOprSlctSprdObject input)
    => new GqlpUnit()
      .Add("first", input.First.Encode())
      .Add("last", input.Last.Encode())
      .AddEncoded("address", input.Address, _itestAddrOprSlctSprd);

  internal static testCatOprSlctSprdEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAddrOprSlctSprdEncoder : IEncoder<ItestAddrOprSlctSprdObject>
{
  public IGqlpValue Encode(ItestAddrOprSlctSprdObject input)
    => new GqlpUnit()
      .Add("street", input.Street.Encode())
      .Add("city", input.City.Encode())
      .Add("country", input.Country.Encode());

  internal static testAddrOprSlctSprdEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operation_selection_spreadEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_selection_spreadEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprSlctSprdObject>(testCatOprSlctSprdEncoder.Factory)
      .AddEncoder<ItestAddrOprSlctSprdObject>(testAddrOprSlctSprdEncoder.Factory);
}
