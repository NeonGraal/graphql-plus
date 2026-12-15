//HintName: test_constraint-alt-domain+Output_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomCnstAltDmnOutpDecoder : NullDecoder<ItestDomCnstAltDmnOutp>
{

  internal static testDomCnstAltDmnOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_alt_domain_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_domain_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDomCnstAltDmnOutp>(testDomCnstAltDmnOutpDecoder.Factory);
}
