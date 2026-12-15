//HintName: test_StarWars_Dec.gen.cs
// Generated from {CurrentDirectory}StarWars.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_StarWars;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEpisodeDecoder : NullDecoder<testEpisode>
{
  public string NewHope { get; set; } = default!;
  public string Empire { get; set; } = default!;
  public string Jedi { get; set; } = default!;

  internal static testEpisodeDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testIdDecoder : NullDecoder<ItestId>
{

  internal static testIdDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_StarWarsDecoders
{
  public static IDecoderRepositoryBuilder Addtest_StarWarsDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEpisode>(testEpisodeDecoder.Factory)
      .AddDecoder<ItestId>(testIdDecoder.Factory);
}
