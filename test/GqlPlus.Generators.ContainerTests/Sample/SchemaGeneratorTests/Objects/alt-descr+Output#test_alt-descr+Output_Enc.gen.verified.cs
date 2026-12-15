//HintName: test_alt-descr+Output_Enc.gen.cs
// Generated from {CurrentDirectory}alt-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDescrOutpEncoder : IEncoder<ItestAltDescrOutpObject>
{
  public IGqlpValue Encode(ItestAltDescrOutpObject input)
    => new GqlpUnit();

  internal static testAltDescrOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_descr_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_descr_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDescrOutpObject>(testAltDescrOutpEncoder.Factory);
}
