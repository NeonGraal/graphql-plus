//HintName: test_object-alt+Output_Enc.gen.cs
// Generated from {CurrentDirectory}object-alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltOutpEncoder : IEncoder<ItestObjAltOutpObject>
{
  public IGqlpValue Encode(ItestObjAltOutpObject input)
    => new GqlpUnit();

  internal static testObjAltOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltOutpTypeEncoder : IEncoder<ItestObjAltOutpTypeObject>
{
  public IGqlpValue Encode(ItestObjAltOutpTypeObject input)
    => new GqlpUnit();

  internal static testObjAltOutpTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alt_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAltOutpObject>(testObjAltOutpEncoder.Factory)
      .AddEncoder<ItestObjAltOutpTypeObject>(testObjAltOutpTypeEncoder.Factory);
}
