//HintName: test_generic-alt-simple+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcAltSmplDualDecoder : NullDecoder<ItestGnrcAltSmplDualObject>
{

  internal static testGnrcAltSmplDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcAltSmplDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_simple_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_alt_simple_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcAltSmplDualObject>(testGnrcAltSmplDualDecoder.Factory);
}
