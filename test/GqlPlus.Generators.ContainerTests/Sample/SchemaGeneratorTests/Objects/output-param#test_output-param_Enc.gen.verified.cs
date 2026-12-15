//HintName: test_output-param_Enc.gen.cs
// Generated from {CurrentDirectory}output-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpParamEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestOutpParamObject>
{
  private readonly Encoder<ItestFldOutpParam> _itestFldOutpParam = encoders.EncoderFor<ItestFldOutpParam>();
  public IGqlpValue Encode(ItestOutpParamObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field(), _itestFldOutpParam);

  internal static testOutpParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpParamEncoder : IEncoder<ItestFldOutpParamObject>
{
  public IGqlpValue Encode(ItestFldOutpParamObject input)
    => new GqlpUnit();

  internal static testFldOutpParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamEncoder : IEncoder<ItestInOutpParamObject>
{
  public IGqlpValue Encode(ItestInOutpParamObject input)
    => new GqlpUnit()
      .Add("param", input.Param.Encode());

  internal static testInOutpParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_paramEncoders
{
  public static IEncoderRepositoryBuilder Addtest_output_paramEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestOutpParamObject>(testOutpParamEncoder.Factory)
      .AddEncoder<ItestFldOutpParamObject>(testFldOutpParamEncoder.Factory)
      .AddEncoder<ItestInOutpParamObject>(testInOutpParamEncoder.Factory);
}
