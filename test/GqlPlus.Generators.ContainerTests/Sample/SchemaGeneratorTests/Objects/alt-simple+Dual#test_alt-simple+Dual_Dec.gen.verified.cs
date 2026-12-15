//HintName: test_alt-simple+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltSmplDualDecoder : NullDecoder<ItestAltSmplDualObject>
{

  internal static testAltSmplDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_simple_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_simple_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltSmplDualObject>(testAltSmplDualDecoder.Factory);
}
