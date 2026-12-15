//HintName: test_alt-mod-param+Input_Dec.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModParamInpDecoder<TMod>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModParamInpDecoder : NullDecoder<ItestAltAltModParamInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltAltModParamInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_param_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_mod_param_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltAltModParamInpObject>(testAltAltModParamInpDecoder.Factory);
}
