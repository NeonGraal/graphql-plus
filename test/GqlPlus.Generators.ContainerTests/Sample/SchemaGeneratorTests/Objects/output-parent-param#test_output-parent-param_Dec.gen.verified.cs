//HintName: test_output-parent-param_Dec.gen.cs
// Generated from {CurrentDirectory}output-parent-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpPrntParamDecoder : NullDecoder<ItestFldOutpPrntParamObject>
{

  internal static testFldOutpPrntParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpPrntParamDecoder : NullDecoder<ItestInOutpPrntParamObject>
{
  public decimal Param { get; set; } = default!;

  internal static testInOutpPrntParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntOutpPrntParamInDecoder : NullDecoder<ItestPrntOutpPrntParamInObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testPrntOutpPrntParamInDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_parent_paramDecoders
{
  public static IDecoderRepositoryBuilder Addtest_output_parent_paramDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFldOutpPrntParamObject>(testFldOutpPrntParamDecoder.Factory)
      .AddDecoder<ItestInOutpPrntParamObject>(testInOutpPrntParamDecoder.Factory)
      .AddDecoder<ItestPrntOutpPrntParamInObject>(testPrntOutpPrntParamInDecoder.Factory);
}
