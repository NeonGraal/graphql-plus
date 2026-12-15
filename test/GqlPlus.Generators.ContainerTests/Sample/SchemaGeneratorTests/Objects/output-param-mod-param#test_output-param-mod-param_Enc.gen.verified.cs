//HintName: test_output-param-mod-param_Enc.gen.cs
// Generated from {CurrentDirectory}output-param-mod-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpParamModParamEncoder<TMod>(
  IEncoderRepository encoders
) : IEncoder<ItestOutpParamModParamObject<TMod>>
{
  private readonly Encoder<ItestDomOutpParamModParam> _itestDomOutpParamModParam = encoders.EncoderFor<ItestDomOutpParamModParam>();
  public IGqlpValue Encode(ItestOutpParamModParamObject<TMod> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field(), _itestDomOutpParamModParam);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamModParamEncoder : IEncoder<ItestInOutpParamModParamObject>
{
  public IGqlpValue Encode(ItestInOutpParamModParamObject input)
    => new GqlpUnit()
      .Add("param", input.Param.Encode());

  internal static testInOutpParamModParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomOutpParamModParamEncoder : IEncoder<ItestDomOutpParamModParam>
{
  public IGqlpValue Encode(ItestDomOutpParamModParam input)
    => input.Value!.Encode();

  internal static testDomOutpParamModParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_param_mod_paramEncoders
{
  public static IEncoderRepositoryBuilder Addtest_output_param_mod_paramEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInOutpParamModParamObject>(testInOutpParamModParamEncoder.Factory)
      .AddEncoder<ItestDomOutpParamModParam>(testDomOutpParamModParamEncoder.Factory);
}
