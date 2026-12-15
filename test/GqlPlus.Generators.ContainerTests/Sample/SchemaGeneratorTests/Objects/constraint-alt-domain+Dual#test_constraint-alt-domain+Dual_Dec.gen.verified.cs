//HintName: test_constraint-alt-domain+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testCnstAltDmnDualDecoder : NullDecoder<ItestCnstAltDmnDualObject>
{

  internal static testCnstAltDmnDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testRefCnstAltDmnDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDomCnstAltDmnDualDecoder : NullDecoder<ItestDomCnstAltDmnDual>
{

  internal static testDomCnstAltDmnDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_constraint_alt_domain_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_domain_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstAltDmnDualObject>(testCnstAltDmnDualDecoder.Factory)
      .AddDecoder<ItestDomCnstAltDmnDual>(testDomCnstAltDmnDualDecoder.Factory);
}
