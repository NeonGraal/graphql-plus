//HintName: test_constraint-alt-domain+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltDmnInpDecoder : NullDecoder<ItestCnstAltDmnInpObject>
{

  internal static testCnstAltDmnInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstAltDmnInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomCnstAltDmnInpDecoder : NullDecoder<ItestDomCnstAltDmnInp>
{

  internal static testDomCnstAltDmnInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_alt_domain_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_domain_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstAltDmnInpObject>(testCnstAltDmnInpDecoder.Factory)
      .AddDecoder<ItestDomCnstAltDmnInp>(testDomCnstAltDmnInpDecoder.Factory);
}
