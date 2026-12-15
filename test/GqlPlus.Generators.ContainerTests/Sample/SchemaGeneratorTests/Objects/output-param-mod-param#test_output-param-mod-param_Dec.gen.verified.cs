//HintName: test_output-param-mod-param_Dec.gen.cs
// Generated from {CurrentDirectory}output-param-mod-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamModParamDecoder : NullDecoder<ItestInOutpParamModParamObject>
{
  public decimal Param { get; set; } = default!;

  internal static testInOutpParamModParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomOutpParamModParamDecoder : NullDecoder<ItestDomOutpParamModParam>
{

  internal static testDomOutpParamModParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_param_mod_paramDecoders
{
  public static IDecoderRepositoryBuilder Addtest_output_param_mod_paramDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInOutpParamModParamObject>(testInOutpParamModParamDecoder.Factory)
      .AddDecoder<ItestDomOutpParamModParam>(testDomOutpParamModParamDecoder.Factory);
}
