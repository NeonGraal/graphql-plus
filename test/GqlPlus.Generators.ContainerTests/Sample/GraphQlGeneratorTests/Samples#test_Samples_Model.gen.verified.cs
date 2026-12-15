//HintName: test_Samples_Model.gen.cs
// Generated from {CurrentDirectory}Samples.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Samples;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testQuery
  : GqlpModelBase
  , ItestQuery
{
  public ItestFullUser? AsFullUser { get; set; }
  public ItestQueryObject? As_Query { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testQueryObject
  : GqlpModelBase
  , ItestQueryObject
{
  public ItestFullUser? User(ItestUserFilter parameter)
    => null;
  public ItestFullUser? User()
    => null;
  public ItestStory? LikeStory(ItestStoryFilter parameter)
    => null;
  public ItestStory? LikeStory()
    => null;
  public string? Field(ItestFieldFilter parameter)
    => null;
  public string? Field()
    => null;
  public ItestFullUser Me { get; set; }
  public string? Picture(ItestPicFilter parameter)
    => null;
  public string? Picture()
    => null;
  public ICollection<ItestProfile>? Profiles(ItestProfileFilter parameter)
    => null;
  public ICollection<ItestProfile>? Profiles()
    => null;
  public string? NearestThing(ItestThingFilter parameter)
    => null;
  public string? NearestThing()
    => null;

  public testQueryObject
    ( ItestFullUser pme
    )
  {
    Me = pme;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testMutation
  : GqlpModelBase
  , ItestMutation
{
  public ItestMutationObject? As_Mutation { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testMutationObject
  : GqlpModelBase
  , ItestMutationObject
{
  public bool? SendEmail(ItestEmail parameter)
    => null;
  public bool? SendEmail()
    => null;

  public testMutationObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUserFilter
  : GqlpModelBase
  , ItestUserFilter
{
  public ItestUserFilterObject? As_UserFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUserFilterObject
  : GqlpModelBase
  , ItestUserFilterObject
{
  public decimal Id { get; set; }

  public testUserFilterObject
    ( decimal pid
    )
  {
    Id = pid;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUser
  : GqlpModelBase
  , ItestUser
{
  public ItestUserObject? As_User { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUserObject
  : GqlpModelBase
  , ItestUserObject
{
  public decimal Id { get; set; }
  public string Name { get; set; }
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public ItestDate Birthday { get; set; }

  public testUserObject
    ( decimal pid
    , string pname
    , string pfirstName
    , string plastName
    , ItestDate pbirthday
    )
  {
    Id = pid;
    Name = pname;
    FirstName = pfirstName;
    LastName = plastName;
    Birthday = pbirthday;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFullUser
  : testUser
  , ItestFullUser
{
  public ItestFullUserObject? As_FullUser { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFullUserObject
  : testUserObject
  , ItestFullUserObject
{
  public string? ProfilePic(ItestPicFilter parameter)
    => null;
  public string? ProfilePic()
    => null;
  public ItestUserList? Friends(ItestFriendsFilter parameter)
    => null;
  public ItestUserList? Friends()
    => null;
  public ItestUserList? MutualFriends(ItestFriendsFilter parameter)
    => null;
  public ItestUserList? MutualFriends()
    => null;

  public testFullUserObject
    ( decimal pid
    , string pname
    , string pfirstName
    , string plastName
    , ItestDate pbirthday
    ) : base(pid, pname, pfirstName, plastName, pbirthday)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUserList
  : GqlpModelBase
  , ItestUserList
{
  public ICollection<ItestUser>? AsUser { get; set; }
  public ItestUserListObject? As_UserList { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testUserListObject
  : GqlpModelBase
  , ItestUserListObject
{
  public decimal Count { get; set; }
  public ICollection<ItestUser> Users { get; set; }

  public testUserListObject
    ( decimal pcount
    , ICollection<ItestUser> pusers
    )
  {
    Count = pcount;
    Users = pusers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testStoryFilter
  : GqlpModelBase
  , ItestStoryFilter
{
  public ItestStoryFilterObject? As_StoryFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testStoryFilterObject
  : GqlpModelBase
  , ItestStoryFilterObject
{
  public decimal StoryID { get; set; }

  public testStoryFilterObject
    ( decimal pstoryID
    )
  {
    StoryID = pstoryID;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testStory
  : GqlpModelBase
  , ItestStory
{
  public ItestStoryObject? As_Story { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testStoryObject
  : GqlpModelBase
  , ItestStoryObject
{
  public decimal LikeCount { get; set; }

  public testStoryObject
    ( decimal plikeCount
    )
  {
    LikeCount = plikeCount;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldFilter
  : GqlpModelBase
  , ItestFieldFilter
{
  public ItestFieldFilterObject? As_FieldFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFieldFilterObject
  : GqlpModelBase
  , ItestFieldFilterObject
{
  public string? Arg { get; set; }

  public testFieldFilterObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPicFilter
  : GqlpModelBase
  , ItestPicFilter
{
  public ItestPicFilterObject? As_PicFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPicFilterObject
  : GqlpModelBase
  , ItestPicFilterObject
{
  public decimal Size { get; set; }
  public decimal Width { get; set; }
  public decimal Height { get; set; }

  public testPicFilterObject
    ( decimal psize
    , decimal pwidth
    , decimal pheight
    )
  {
    Size = psize;
    Width = pwidth;
    Height = pheight;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFriendsFilter
  : GqlpModelBase
  , ItestFriendsFilter
{
  public ItestFriendsFilterObject? As_FriendsFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFriendsFilterObject
  : GqlpModelBase
  , ItestFriendsFilterObject
{
  public decimal First { get; set; }

  public testFriendsFilterObject
    ( decimal pfirst
    )
  {
    First = pfirst;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testProfile
  : testUser
  , ItestProfile
{
  public ItestPage? AsPage { get; set; }
  public ItestProfileObject? As_Profile { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testProfileObject
  : testUserObject
  , ItestProfileObject
{
  public string Handle { get; set; }

  public testProfileObject
    ( decimal pid
    , string pname
    , string pfirstName
    , string plastName
    , ItestDate pbirthday
    , string phandle
    ) : base(pid, pname, pfirstName, plastName, pbirthday)
  {
    Handle = phandle;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testProfileFilter
  : GqlpModelBase
  , ItestProfileFilter
{
  public ItestProfileFilterObject? As_ProfileFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testProfileFilterObject
  : GqlpModelBase
  , ItestProfileFilterObject
{
  public ICollection<string> Handles { get; set; }

  public testProfileFilterObject
    ( ICollection<string> phandles
    )
  {
    Handles = phandles;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPage
  : GqlpModelBase
  , ItestPage
{
  public ItestPageObject? As_Page { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPageObject
  : GqlpModelBase
  , ItestPageObject
{
  public string Handle { get; set; }
  public ItestUserList Likers { get; set; }

  public testPageObject
    ( string phandle
    , ItestUserList plikers
    )
  {
    Handle = phandle;
    Likers = plikers;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testIncludeParams
  : GqlpModelBase
  , ItestIncludeParams
{
  public ItestIncludeParamsObject? As_IncludeParams { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testIncludeParamsObject
  : GqlpModelBase
  , ItestIncludeParamsObject
{
  public bool If { get; set; }

  public testIncludeParamsObject
    ( bool pif
    )
  {
    If = pif;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testEmail
  : GqlpModelBase
  , ItestEmail
{
  public ItestEmailObject? As_Email { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testEmailObject
  : GqlpModelBase
  , ItestEmailObject
{
  public string Message { get; set; }

  public testEmailObject
    ( string pmessage
    )
  {
    Message = pmessage;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testThingFilter
  : GqlpModelBase
  , ItestThingFilter
{
  public ItestThingFilterObject? As_ThingFilter { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testThingFilterObject
  : GqlpModelBase
  , ItestThingFilterObject
{
  public ItestLocation Location { get; set; }

  public testThingFilterObject
    ( ItestLocation plocation
    )
  {
    Location = plocation;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testLocation
  : GqlpModelBase
  , ItestLocation
{
  public ItestLocationObject? As_Location { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testLocationObject
  : GqlpModelBase
  , ItestLocationObject
{
  public decimal Lat { get; set; }
  public decimal Lon { get; set; }

  public testLocationObject
    ( decimal plat
    , decimal plon
    )
  {
    Lat = plat;
    Lon = plon;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInt
  : GqlpDomainNumber
  , ItestInt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDate
  : GqlpDomainString
  , ItestDate
{
}
