//HintName: test_Built-In_Enc.gen.cs
// Generated from {CurrentDirectory}Built-In.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Built_In;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_CollectionsEncoder : IEncoder<Itest_CollectionsObject>
{
  public IGqlpValue Encode(Itest_CollectionsObject input)
    => new GqlpUnit();

  internal static test_CollectionsEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierKeyedEncoder<TModifierKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_ModifierKeyedObject<TModifierKind>>
{
  private readonly Encoder<Itest_ModifierObject<TModifierKind>> _itest_Modifier = encoders.EncoderFor<Itest_ModifierObject<TModifierKind>>();
  private readonly Encoder<Itest_TypeSimple> _itest_TypeSimple = encoders.EncoderFor<Itest_TypeSimple>();
  public IGqlpValue Encode(Itest_ModifierKeyedObject<TModifierKind> input)
    => _itest_Modifier.Encode(input)
      .AddEncoded("by", input.By, _itest_TypeSimple)
      .Add("isOptional", input.IsOptional.Encode());
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifiersEncoder : IEncoder<Itest_ModifiersObject>
{
  public IGqlpValue Encode(Itest_ModifiersObject input)
    => new GqlpUnit();

  internal static test_ModifiersEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierKindEncoder : IEncoder<test_ModifierKind>
{
  public IGqlpValue Encode(test_ModifierKind input)
    => input.EncodeEnum("_ModifierKind");

  internal static test_ModifierKindEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ModifierEncoder<TModifierKind>(
  IEncoderRepository encoders
) : IEncoder<Itest_ModifierObject<TModifierKind>>
{
  private readonly Encoder<TModifierKind> _modifierKind = encoders.EncoderFor<TModifierKind>();
  public IGqlpValue Encode(Itest_ModifierObject<TModifierKind> input)
    => new GqlpUnit()
      .AddEncoded("modifierKind", input.ModifierKind, _modifierKind);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_Built_InEncoders
{
  public static IEncoderRepositoryBuilder Addtest_Built_InEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<Itest_CollectionsObject>(test_CollectionsEncoder.Factory)
      .AddEncoder<Itest_ModifiersObject>(test_ModifiersEncoder.Factory)
      .AddEncoder<test_ModifierKind>(test_ModifierKindEncoder.Factory);
}
