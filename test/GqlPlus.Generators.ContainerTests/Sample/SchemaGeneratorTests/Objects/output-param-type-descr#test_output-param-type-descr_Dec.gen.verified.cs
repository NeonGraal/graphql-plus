//HintName: test_output-param-type-descr_Dec.gen.cs
// Generated from {CurrentDirectory}output-param-type-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_type_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpParamTypeDescrDecoder : NullDecoder<ItestFldOutpParamTypeDescrObject>
{

  internal static testFldOutpParamTypeDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInOutpParamTypeDescrDecoder : NullDecoder<ItestInOutpParamTypeDescrObject>
{
  public decimal Param { get; set; } = default!;

  internal static testInOutpParamTypeDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_param_type_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_output_param_type_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFldOutpParamTypeDescrObject>(testFldOutpParamTypeDescrDecoder.Factory)
      .AddDecoder<ItestInOutpParamTypeDescrObject>(testInOutpParamTypeDescrDecoder.Factory);
}
