//HintName: test_alt-descr+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testAltDescrDualDecoder : NullDecoder<ItestAltDescrDualObject>
{

  internal static testAltDescrDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_alt_descr_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_descr_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltDescrDualObject>(testAltDescrDualDecoder.Factory);
}
