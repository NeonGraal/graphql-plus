//HintName: test_generic-alt-simple+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcAltSmplInpDecoder : NullDecoder<ItestGnrcAltSmplInpObject>
{

  internal static testGnrcAltSmplInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcAltSmplInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_simple_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_alt_simple_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcAltSmplInpObject>(testGnrcAltSmplInpDecoder.Factory);
}
