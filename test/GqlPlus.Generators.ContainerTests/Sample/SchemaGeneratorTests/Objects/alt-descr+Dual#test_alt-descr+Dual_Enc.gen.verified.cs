//HintName: test_alt-descr+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDescrDualEncoder : IEncoder<ItestAltDescrDualObject>
{
  public IGqlpValue Encode(ItestAltDescrDualObject input)
    => new GqlpUnit();

  internal static testAltDescrDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_descr_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_descr_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDescrDualObject>(testAltDescrDualEncoder.Factory);
}
