//HintName: test_alt-simple+Output_Enc.gen.cs
// Generated from {CurrentDirectory}alt-simple+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltSmplOutpEncoder : IEncoder<ItestAltSmplOutpObject>
{
  public IGqlpValue Encode(ItestAltSmplOutpObject input)
    => new GqlpUnit();

  internal static testAltSmplOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_simple_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_simple_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltSmplOutpObject>(testAltSmplOutpEncoder.Factory);
}
