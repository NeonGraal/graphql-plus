//HintName: test_default_Enc.gen.cs
// Generated from {CurrentDirectory}default.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_default;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testQueryEncoder : IEncoder<ItestQueryObject>
{
  public IGqlpValue Encode(ItestQueryObject input)
    => new GqlpUnit();

  internal static testQueryEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testMutationEncoder : IEncoder<ItestMutationObject>
{
  public IGqlpValue Encode(ItestMutationObject input)
    => new GqlpUnit();

  internal static testMutationEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testSubscriptionEncoder : IEncoder<ItestSubscriptionObject>
{
  public IGqlpValue Encode(ItestSubscriptionObject input)
    => new GqlpUnit();

  internal static testSubscriptionEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_SchemaEncoder : IEncoder<Itest_SchemaObject>
{
  public IGqlpValue Encode(Itest_SchemaObject input)
    => new GqlpUnit();

  internal static test_SchemaEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_defaultEncoders
{
  public static IEncoderRepositoryBuilder Addtest_defaultEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestQueryObject>(testQueryEncoder.Factory)
      .AddEncoder<ItestMutationObject>(testMutationEncoder.Factory)
      .AddEncoder<ItestSubscriptionObject>(testSubscriptionEncoder.Factory)
      .AddEncoder<Itest_SchemaObject>(test_SchemaEncoder.Factory);
}
