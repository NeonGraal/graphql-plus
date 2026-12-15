//HintName: test_Samples_Intf.gen.cs
// Generated from {CurrentDirectory}Samples.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Samples;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestQuery
  : IGqlpInterfaceBase
{
  ItestFullUser? AsFullUser { get; }
  ItestQueryObject? As_Query { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestQueryObject
  : IGqlpInterfaceBase
{
  ItestFullUser? User(ItestUserFilter parameter);
  ItestFullUser? User();
  ItestStory? LikeStory(ItestStoryFilter parameter);
  ItestStory? LikeStory();
  string? Field(ItestFieldFilter parameter);
  string? Field();
  ItestFullUser Me { get; }
  string? Picture(ItestPicFilter parameter);
  string? Picture();
  ICollection<ItestProfile>? Profiles(ItestProfileFilter parameter);
  ICollection<ItestProfile>? Profiles();
  string? NearestThing(ItestThingFilter parameter);
  string? NearestThing();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestMutation
  : IGqlpInterfaceBase
{
  ItestMutationObject? As_Mutation { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestMutationObject
  : IGqlpInterfaceBase
{
  bool? SendEmail(ItestEmail parameter);
  bool? SendEmail();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUserFilter
  : IGqlpInterfaceBase
{
  ItestUserFilterObject? As_UserFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUserFilterObject
  : IGqlpInterfaceBase
{
  decimal Id { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUser
  : IGqlpInterfaceBase
{
  ItestUserObject? As_User { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUserObject
  : IGqlpInterfaceBase
{
  decimal Id { get; }
  string Name { get; }
  string FirstName { get; }
  string LastName { get; }
  ItestDate Birthday { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFullUser
  : ItestUser
{
  ItestFullUserObject? As_FullUser { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFullUserObject
  : ItestUserObject
{
  string? ProfilePic(ItestPicFilter parameter);
  string? ProfilePic();
  ItestUserList? Friends(ItestFriendsFilter parameter);
  ItestUserList? Friends();
  ItestUserList? MutualFriends(ItestFriendsFilter parameter);
  ItestUserList? MutualFriends();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUserList
  : IGqlpInterfaceBase
{
  ICollection<ItestUser>? AsUser { get; }
  ItestUserListObject? As_UserList { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestUserListObject
  : IGqlpInterfaceBase
{
  decimal Count { get; }
  ICollection<ItestUser> Users { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestStoryFilter
  : IGqlpInterfaceBase
{
  ItestStoryFilterObject? As_StoryFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestStoryFilterObject
  : IGqlpInterfaceBase
{
  decimal StoryID { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestStory
  : IGqlpInterfaceBase
{
  ItestStoryObject? As_Story { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestStoryObject
  : IGqlpInterfaceBase
{
  decimal LikeCount { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldFilter
  : IGqlpInterfaceBase
{
  ItestFieldFilterObject? As_FieldFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldFilterObject
  : IGqlpInterfaceBase
{
  string? Arg { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPicFilter
  : IGqlpInterfaceBase
{
  ItestPicFilterObject? As_PicFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPicFilterObject
  : IGqlpInterfaceBase
{
  decimal Size { get; }
  decimal Width { get; }
  decimal Height { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFriendsFilter
  : IGqlpInterfaceBase
{
  ItestFriendsFilterObject? As_FriendsFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFriendsFilterObject
  : IGqlpInterfaceBase
{
  decimal First { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestProfile
  : ItestUser
{
  ItestPage? AsPage { get; }
  ItestProfileObject? As_Profile { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestProfileObject
  : ItestUserObject
{
  string Handle { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestProfileFilter
  : IGqlpInterfaceBase
{
  ItestProfileFilterObject? As_ProfileFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestProfileFilterObject
  : IGqlpInterfaceBase
{
  ICollection<string> Handles { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPage
  : IGqlpInterfaceBase
{
  ItestPageObject? As_Page { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPageObject
  : IGqlpInterfaceBase
{
  string Handle { get; }
  ItestUserList Likers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestIncludeParams
  : IGqlpInterfaceBase
{
  ItestIncludeParamsObject? As_IncludeParams { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestIncludeParamsObject
  : IGqlpInterfaceBase
{
  bool If { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestEmail
  : IGqlpInterfaceBase
{
  ItestEmailObject? As_Email { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestEmailObject
  : IGqlpInterfaceBase
{
  string Message { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestThingFilter
  : IGqlpInterfaceBase
{
  ItestThingFilterObject? As_ThingFilter { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestThingFilterObject
  : IGqlpInterfaceBase
{
  ItestLocation Location { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestLocation
  : IGqlpInterfaceBase
{
  ItestLocationObject? As_Location { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestLocationObject
  : IGqlpInterfaceBase
{
  decimal Lat { get; }
  decimal Lon { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInt
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDate
  : IGqlpDomainString
{
}
