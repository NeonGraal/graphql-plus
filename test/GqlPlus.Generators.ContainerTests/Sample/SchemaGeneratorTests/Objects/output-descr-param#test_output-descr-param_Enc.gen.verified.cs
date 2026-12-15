//HintName: test_output-descr-param_Enc.gen.cs
// Generated from {CurrentDirectory}output-descr-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_descr_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpDescrParamEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestOutpDescrParamObject>
{
  private readonly Encoder<ItestFldOutpDescrParam> _itestFldOutpDescrParam = encoders.EncoderFor<ItestFldOutpDescrParam>();
  public IGqlpValue Encode(ItestOutpDescrParamObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field(), _itestFldOutpDescrParam);

  internal static testOutpDescrParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpDescrParamEncoder : IEncoder<ItestFldOutpDescrParamObject>
{
  public IGqlpValue Encode(ItestFldOutpDescrParamObject input)
    => new GqlpUnit();

  internal static testFldOutpDescrParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpDescrParamEncoder : IEncoder<ItestInOutpDescrParamObject>
{
  public IGqlpValue Encode(ItestInOutpDescrParamObject input)
    => new GqlpUnit()
      .Add("param", input.Param.Encode());

  internal static testInOutpDescrParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_descr_paramEncoders
{
  public static IEncoderRepositoryBuilder Addtest_output_descr_paramEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestOutpDescrParamObject>(testOutpDescrParamEncoder.Factory)
      .AddEncoder<ItestFldOutpDescrParamObject>(testFldOutpDescrParamEncoder.Factory)
      .AddEncoder<ItestInOutpDescrParamObject>(testInOutpDescrParamEncoder.Factory);
}
