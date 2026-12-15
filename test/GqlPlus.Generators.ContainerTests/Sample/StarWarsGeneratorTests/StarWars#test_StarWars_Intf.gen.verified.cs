//HintName: test_StarWars_Intf.gen.cs
// Generated from {CurrentDirectory}StarWars.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_StarWars;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestQuery
  : IGqlpInterfaceBase
{
  ItestQueryObject? As_Query { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestQueryObject
  : IGqlpInterfaceBase
{
  ItestCharacter? Hero(testEpisode? parameter);
  ItestCharacter? Hero();
  ItestHuman? Human(string parameter);
  ItestHuman? Human();
  ItestDroid? Droid(ItestId parameter);
  ItestDroid? Droid();
  ICollection<ItestCharacter>? Characters(ICollection<ItestId>? parameter);
  ICollection<ItestCharacter>? Characters();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEpisode
{
  NewHope,
  Empire,
  Jedi,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestId
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRole
  : IGqlpInterfaceBase
{
  ItestRoleObject? As_Role { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRoleObject
  : IGqlpInterfaceBase
{
  ItestId Id { get; }
  string Name { get; }
  ICollection<testEpisode> AppearsIn { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAssociate
  : ItestRole
{
  ItestAssociateObject? As_Associate { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAssociateObject
  : ItestRoleObject
{
  ICollection<ItestRole> Friends { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestHuman
  : ItestAssociate
{
  ItestHumanObject? As_Human { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestHumanObject
  : ItestAssociateObject
{
  string? HomePlanet { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDroid
  : ItestAssociate
{
  ItestDroidObject? As_Droid { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDroidObject
  : ItestAssociateObject
{
  string PrimaryFunction { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCharacter
  : IGqlpInterfaceBase
{
  ItestHuman? AsHuman { get; }
  ItestDroid? AsDroid { get; }
  ItestCharacterObject? As_Character { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCharacterObject
  : IGqlpInterfaceBase
{
}
