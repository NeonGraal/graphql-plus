//HintName: test_constraint-field-domain+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-field-domain+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_domain_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstFieldDmnInpDecoder : NullDecoder<ItestCnstFieldDmnInpObject>
{

  internal static testCnstFieldDmnInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstFieldDmnInpDecoder<TRef>
{
  public TRef Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomCnstFieldDmnInpDecoder : NullDecoder<ItestDomCnstFieldDmnInp>
{

  internal static testDomCnstFieldDmnInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_field_domain_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_field_domain_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstFieldDmnInpObject>(testCnstFieldDmnInpDecoder.Factory)
      .AddDecoder<ItestDomCnstFieldDmnInp>(testDomCnstFieldDmnInpDecoder.Factory);
}
