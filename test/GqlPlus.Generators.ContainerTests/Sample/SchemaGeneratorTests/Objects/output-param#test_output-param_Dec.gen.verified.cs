//HintName: test_output-param_Dec.gen.cs
// Generated from {CurrentDirectory}output-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpParamDecoder : NullDecoder<ItestFldOutpParamObject>
{

  internal static testFldOutpParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamDecoder : NullDecoder<ItestInOutpParamObject>
{
  public decimal Param { get; set; } = default!;

  internal static testInOutpParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_paramDecoders
{
  public static IDecoderRepositoryBuilder Addtest_output_paramDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFldOutpParamObject>(testFldOutpParamDecoder.Factory)
      .AddDecoder<ItestInOutpParamObject>(testInOutpParamDecoder.Factory);
}
