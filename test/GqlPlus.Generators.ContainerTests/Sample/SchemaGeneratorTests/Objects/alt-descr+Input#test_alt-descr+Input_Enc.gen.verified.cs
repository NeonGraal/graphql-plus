//HintName: test_alt-descr+Input_Enc.gen.cs
// Generated from {CurrentDirectory}alt-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDescrInpEncoder : IEncoder<ItestAltDescrInpObject>
{
  public IGqlpValue Encode(ItestAltDescrInpObject input)
    => new GqlpUnit();

  internal static testAltDescrInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_descr_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_descr_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDescrInpObject>(testAltDescrInpEncoder.Factory);
}
