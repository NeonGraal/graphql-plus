//HintName: test_object-alt-enum+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testObjAltEnumDualDecoder : NullDecoder<ItestObjAltEnumDualObject>
{

  internal static testObjAltEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_object_alt_enum_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_alt_enum_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjAltEnumDualObject>(testObjAltEnumDualDecoder.Factory);
}
