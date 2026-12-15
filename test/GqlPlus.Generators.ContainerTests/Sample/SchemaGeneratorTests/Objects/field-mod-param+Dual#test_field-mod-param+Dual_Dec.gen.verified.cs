//HintName: test_field-mod-param+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModParamDualDecoder<TMod>
{
  public IDictionary<TMod, ItestFldFieldModParamDual> Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldModParamDualDecoder : NullDecoder<ItestFldFieldModParamDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldModParamDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_param_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_mod_param_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFldFieldModParamDualObject>(testFldFieldModParamDualDecoder.Factory);
}
