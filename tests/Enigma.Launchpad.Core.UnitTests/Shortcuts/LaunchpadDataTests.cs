using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Launchpad.Core.Shortcuts;
using Xunit;

namespace Enigma.Launchpad.Core.UnitTests.Shortcuts;

public sealed class LaunchpadDataTests
{
    private static readonly Profile Work = Profile.Create("Work");
    private static readonly Profile Home = Profile.Create("Home");
    private static readonly Profile Lab = Profile.Create("Lab");

    [Fact]
    public void Empty_HasOneEmptyDefaultProfile_InUse_AndTheCurrentVersion()
    {
        Assert.Equal(LaunchpadData.CurrentVersion, LaunchpadData.Empty.Version);

        Profile profile = Assert.Single(LaunchpadData.Empty.Profiles);
        Assert.Equal(Profile.DefaultName, profile.Name);
        Assert.Same(profile, LaunchpadData.Empty.ActiveProfile);
        Assert.Empty(profile.Workspaces);
    }

    [Fact]
    public void WithProfile_ReplacesThatProfileOnly()
    {
        Profile changed = Home.AddWorkspace(Workspace.Create("Dev"));

        LaunchpadData data = ThreeProfiles(active: Work).WithProfile(changed);

        Assert.Same(changed, data.Profiles[1]);
        Assert.Same(Work, data.Profiles[0]);
        Assert.Same(Lab, data.Profiles[2]);
        Assert.Equal(Work.Id, data.ActiveProfileId);
        Assert.Throws<ArgumentException>(() => data.WithProfile(Profile.Create("Unknown")));
    }

    [Fact]
    public void ActiveProfile_FallsBackToTheFirst_WhenTheIdentityIsUnknown()
        => Assert.Same(Work, (ThreeProfiles(active: Home) with { ActiveProfileId = Guid.NewGuid() }).ActiveProfile);

    [Fact]
    public void ActiveProfile_OfADocumentWithoutProfiles_Throws()
        => Assert.Throws<InvalidOperationException>(() => new LaunchpadData(LaunchpadData.CurrentVersion, Guid.NewGuid(), []).ActiveProfile);

    [Fact]
    public void WithActiveProfile_SwitchesTheProfileInUse()
    {
        LaunchpadData data = ThreeProfiles(active: Work).WithActiveProfile(Lab.Id);

        Assert.Same(Lab, data.ActiveProfile);
    }

    [Fact]
    public void WithActiveProfile_RefusesAnUnknownProfile()
        => Assert.Throws<ArgumentException>(() => ThreeProfiles(active: Work).WithActiveProfile(Guid.NewGuid()));

    [Fact]
    public void AddProfile_AppendsByDefault_AndKeepsTheProfileInUse()
    {
        Profile travel = Profile.Create("Travel");

        LaunchpadData data = ThreeProfiles(active: Home).AddProfile(travel);

        Assert.Equal(["Work", "Home", "Lab", "Travel"], data.Profiles.Select(profile => profile.Name));
        Assert.Same(Home, data.ActiveProfile);
    }

    [Fact]
    public void AddProfile_InsertsAtAnIndex()
    {
        LaunchpadData data = ThreeProfiles(active: Home).AddProfile(Profile.Create("Travel"), 1);

        Assert.Equal(["Work", "Travel", "Home", "Lab"], data.Profiles.Select(profile => profile.Name));
    }

    [Fact]
    public void AddProfile_RefusesADuplicateIdentity_AndAnIndexOutsideTheList()
    {
        LaunchpadData data = ThreeProfiles(active: Home);

        Assert.Throws<ArgumentException>(() => data.AddProfile(Work with { Name = "Copy" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.AddProfile(Profile.Create("Travel"), 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.AddProfile(Profile.Create("Travel"), -1));
    }

    [Fact]
    public void RenameProfile_ChangesOnlyItsName()
    {
        LaunchpadData data = ThreeProfiles(active: Home).RenameProfile(Lab.Id, "Workshop");

        Assert.Equal(["Work", "Home", "Workshop"], data.Profiles.Select(profile => profile.Name));
        Assert.Equal(Lab.Id, data.Profiles[2].Id);
    }

    [Fact]
    public void ImportInto_ChangesOnlyTheNamedProfile_AndKeepsTheProfileInUse()
    {
        Profile source = new(Guid.NewGuid(), "Shared", [new Workspace(Guid.NewGuid(), "Reading", [new ShortcutGroup(Guid.NewGuid(), "Docs", ShortcutKind.Url, [])])]);

        LaunchpadData data = ThreeProfiles(active: Work).ImportInto(Home.Id, source);

        Assert.Equal(Work.Id, data.ActiveProfile.Id);
        Assert.Equal(["Work", "Home", "Lab"], data.Profiles.Select(profile => profile.Name));
        Assert.Equal("Docs", Assert.Single(Assert.Single(data.Profiles[1].Workspaces).Groups).Name);
        Assert.Same(Work, data.Profiles[0]);
        Assert.Same(Lab, data.Profiles[2]);
    }

    [Fact]
    public void ImportInto_RefusesAnUnknownProfile()
        => Assert.Throws<ArgumentException>(() => ThreeProfiles(active: Work).ImportInto(Guid.NewGuid(), Profile.Create("Shared")));

    [Fact]
    public void RemoveProfile_ThatIsNotInUse_KeepsTheProfileInUse()
    {
        LaunchpadData data = ThreeProfiles(active: Home).RemoveProfile(Work.Id);

        Assert.Equal(["Home", "Lab"], data.Profiles.Select(profile => profile.Name));
        Assert.Same(Home, data.ActiveProfile);
    }

    [Fact]
    public void RemoveProfile_InUse_UsesTheOneThatTookItsPlace()
    {
        LaunchpadData data = ThreeProfiles(active: Home).RemoveProfile(Home.Id);

        Assert.Same(Lab, data.ActiveProfile);
    }

    [Fact]
    public void RemoveProfile_InUse_AtTheEnd_UsesTheOneBeforeIt()
    {
        LaunchpadData data = ThreeProfiles(active: Lab).RemoveProfile(Lab.Id);

        Assert.Same(Home, data.ActiveProfile);
    }

    [Fact]
    public void RemoveProfile_RefusesTheLastOne_AndAnUnknownOne()
    {
        Assert.Throws<InvalidOperationException>(() => LaunchpadData.Of(Work).RemoveProfile(Work.Id));
        Assert.Throws<ArgumentException>(() => ThreeProfiles(active: Work).RemoveProfile(Guid.NewGuid()));
    }

    [Theory]
    [InlineData(0, 1, true)]
    [InlineData(0, 2, true)]
    [InlineData(0, -1, false)]
    [InlineData(2, 1, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, -1, true)]
    public void CanMoveProfile_StaysInsideTheList(int index, int offset, bool expected)
    {
        LaunchpadData data = ThreeProfiles(active: Work);

        Assert.Equal(expected, data.CanMoveProfile(data.Profiles[index].Id, offset));
    }

    [Fact]
    public void MoveProfile_ReordersTheList_AndKeepsTheProfileInUse()
    {
        LaunchpadData data = ThreeProfiles(active: Home).MoveProfile(Lab.Id, -2);

        Assert.Equal(["Lab", "Work", "Home"], data.Profiles.Select(profile => profile.Name));
        Assert.Same(Home, data.ActiveProfile);
    }

    [Fact]
    public void MoveProfile_RefusesAMoveOutOfTheList()
        => Assert.Throws<ArgumentException>(() => ThreeProfiles(active: Home).MoveProfile(Work.Id, -1));

    [Fact]
    public void Normalised_GivesADocumentWithoutProfiles_ADefaultOne_InUse()
    {
        LaunchpadData data = new LaunchpadData(LaunchpadData.CurrentVersion, Guid.NewGuid(), []).Normalised();

        Profile profile = Assert.Single(data.Profiles);
        Assert.Equal(Profile.DefaultName, profile.Name);
        Assert.Equal(profile.Id, data.ActiveProfileId);
    }

    [Fact]
    public void Normalised_PointsAnUnknownIdentity_AtTheFirstProfile()
        => Assert.Equal(Work.Id, (ThreeProfiles(active: Lab) with { ActiveProfileId = Guid.NewGuid() }).Normalised().ActiveProfileId);

    [Fact]
    public void Normalised_LeavesAUsableDocumentAsItIs()
    {
        LaunchpadData data = ThreeProfiles(active: Lab);

        Assert.Same(data, data.Normalised());
    }

    private static LaunchpadData ThreeProfiles(Profile active)
        => new(LaunchpadData.CurrentVersion, active.Id, [Work, Home, Lab]);

    [Fact]
    public void WithFoundIcon_ChangesThatShortcutAlone_WhereverItIsNow()
    {
        Shortcut code = new(Guid.NewGuid(), "Code", "code");
        Shortcut git = new(Guid.NewGuid(), "Git", "git");
        ShortcutGroup tools = new(Guid.NewGuid(), "Tools", ShortcutKind.Application, [git, code with { Name = "Renamed" }]);
        Profile other = Profile.Create("Other").AddWorkspace(new Workspace(Guid.NewGuid(), "Dev", [tools]));
        LaunchpadData data = LaunchpadData.Empty.AddProfile(other);
        ShortcutIcon icon = new("found");

        LaunchpadData changed = data.WithFoundIcon(code, icon);

        IReadOnlyList<Shortcut> shortcuts = changed.FindProfile(other.Id)!.Workspaces[0].Groups[0].Shortcuts;
        Assert.Same(git, shortcuts[0]);
        Assert.Equal(code with { Name = "Renamed", Icon = icon }, shortcuts[1]);
        Assert.Same(data.Profiles[0], changed.Profiles[0]);
        Assert.Equal(data.ActiveProfileId, changed.ActiveProfileId);
    }

    [Fact]
    public void WithFoundIcon_LeavesTheDocumentAlone_WhenTheShortcutIsNoLongerTheOneLookedUp()
    {
        Shortcut code = new(Guid.NewGuid(), "Code", "code", Icon: new ShortcutIcon("old"));
        LaunchpadData data = LaunchpadData.Of(Profile.Create("Work").AddWorkspace(
            new Workspace(Guid.NewGuid(), "Dev", [new ShortcutGroup(Guid.NewGuid(), "Tools", ShortcutKind.Application, [code])])));
        ShortcutIcon icon = new("found");

        Assert.Same(data, data.WithFoundIcon(code with { Id = Guid.NewGuid() }, icon));
        Assert.Same(data, data.WithFoundIcon(code with { Target = "other" }, icon));
        Assert.Same(data, data.WithFoundIcon(code with { Icon = null }, icon));
        Assert.NotSame(data, data.WithFoundIcon(code, icon));
    }
}
