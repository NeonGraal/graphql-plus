//HintName: test_operation-selection_Enc.gen.cs
// Generated from {CurrentDirectory}operation-selection.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_selection;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCatOprSlctEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestCatOprSlctObject>
{
  private readonly Encoder<ItestAddrOprSlct> _itestAddrOprSlct = encoders.EncoderFor<ItestAddrOprSlct>();
  public IGqlpValue Encode(ItestCatOprSlctObject input)
    => new GqlpUnit()
      .Add("first", input.First.Encode())
      .Add("last", input.Last.Encode())
      .AddEncoded("address", input.Address, _itestAddrOprSlct);

  internal static testCatOprSlctEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAddrOprSlctEncoder : IEncoder<ItestAddrOprSlctObject>
{
  public IGqlpValue Encode(ItestAddrOprSlctObject input)
    => new GqlpUnit()
      .Add("street", input.Street.Encode())
      .Add("city", input.City.Encode())
      .Add("country", input.Country.Encode());

  internal static testAddrOprSlctEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operation_selectionEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_selectionEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprSlctObject>(testCatOprSlctEncoder.Factory)
      .AddEncoder<ItestAddrOprSlctObject>(testAddrOprSlctEncoder.Factory);
}
