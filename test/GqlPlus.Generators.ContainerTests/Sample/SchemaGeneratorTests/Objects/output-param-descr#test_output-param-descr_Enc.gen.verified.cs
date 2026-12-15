//HintName: test_output-param-descr_Enc.gen.cs
// Generated from {CurrentDirectory}output-param-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpParamDescrEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestOutpParamDescrObject>
{
  private readonly Encoder<ItestFldOutpParamDescr> _itestFldOutpParamDescr = encoders.EncoderFor<ItestFldOutpParamDescr>();
  public IGqlpValue Encode(ItestOutpParamDescrObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field(), _itestFldOutpParamDescr);

  internal static testOutpParamDescrEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpParamDescrEncoder : IEncoder<ItestFldOutpParamDescrObject>
{
  public IGqlpValue Encode(ItestFldOutpParamDescrObject input)
    => new GqlpUnit();

  internal static testFldOutpParamDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamDescrEncoder : IEncoder<ItestInOutpParamDescrObject>
{
  public IGqlpValue Encode(ItestInOutpParamDescrObject input)
    => new GqlpUnit()
      .Add("param", input.Param.Encode());

  internal static testInOutpParamDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_param_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_output_param_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestOutpParamDescrObject>(testOutpParamDescrEncoder.Factory)
      .AddEncoder<ItestFldOutpParamDescrObject>(testFldOutpParamDescrEncoder.Factory)
      .AddEncoder<ItestInOutpParamDescrObject>(testInOutpParamDescrEncoder.Factory);
}
