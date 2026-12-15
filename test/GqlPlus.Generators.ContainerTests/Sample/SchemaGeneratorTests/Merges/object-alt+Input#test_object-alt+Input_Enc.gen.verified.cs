//HintName: test_object-alt+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltInpEncoder : IEncoder<ItestObjAltInpObject>
{
  public IGqlpValue Encode(ItestObjAltInpObject input)
    => new GqlpUnit();

  internal static testObjAltInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltInpTypeEncoder : IEncoder<ItestObjAltInpTypeObject>
{
  public IGqlpValue Encode(ItestObjAltInpTypeObject input)
    => new GqlpUnit();

  internal static testObjAltInpTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alt_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAltInpObject>(testObjAltInpEncoder.Factory)
      .AddEncoder<ItestObjAltInpTypeObject>(testObjAltInpTypeEncoder.Factory);
}
