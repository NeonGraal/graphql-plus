//HintName: test_descr-complex_Enc.gen.cs
// Generated from {CurrentDirectory}descr-complex.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_complex;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDescrCmplEncoder : IEncoder<ItestDescrCmplObject>
{
  public IGqlpValue Encode(ItestDescrCmplObject input)
    => new GqlpUnit();

  internal static testDescrCmplEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_descr_complexEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descr_complexEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrCmplObject>(testDescrCmplEncoder.Factory);
}
