//HintName: test_object-alt-enum+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumDualEncoder : IEncoder<ItestObjAltEnumDualObject>
{
  public IGqlpValue Encode(ItestObjAltEnumDualObject input)
    => new GqlpUnit();

  internal static testObjAltEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_enum_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alt_enum_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAltEnumDualObject>(testObjAltEnumDualEncoder.Factory);
}
