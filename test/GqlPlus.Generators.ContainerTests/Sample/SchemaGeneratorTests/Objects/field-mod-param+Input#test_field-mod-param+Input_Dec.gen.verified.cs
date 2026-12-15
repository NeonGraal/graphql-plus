//HintName: test_field-mod-param+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModParamInpDecoder<TMod>
{
  public IDictionary<TMod, ItestFldFieldModParamInp> Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldModParamInpDecoder : NullDecoder<ItestFldFieldModParamInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldModParamInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_param_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_mod_param_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFldFieldModParamInpObject>(testFldFieldModParamInpDecoder.Factory);
}
