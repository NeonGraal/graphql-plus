//HintName: test_constraint-field-domain+Output_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-field-domain+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_domain_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomCnstFieldDmnOutpDecoder : NullDecoder<ItestDomCnstFieldDmnOutp>
{

  internal static testDomCnstFieldDmnOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_field_domain_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_field_domain_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDomCnstFieldDmnOutp>(testDomCnstFieldDmnOutpDecoder.Factory);
}
