using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Capabilities;

public sealed class AuthenticationProviderKitDescriptorTests
{
    private static readonly AuthenticationProviderKitId KitId = new("dastan.aspnetcore.oidc");
    private static readonly AuthenticationProviderTypeId TypeId = new("oidc");
    private static readonly AuthenticationCapabilityId SignIn = new("federated-interactive-sign-in");
    private static readonly AuthenticationCapabilityId Renewal = new("credential-renewal");

    [Fact]
    public void PreservesKitIdentityAndDeclaredSupport()
    {
        var kit = new AuthenticationProviderKitDescriptor(KitId, TypeId, [SignIn]);
        Assert.Equal(KitId, kit.KitId);
        Assert.Equal(TypeId, kit.TypeId);
        Assert.True(kit.Supports(new AuthenticationCapabilityId(SignIn.Value)));
        Assert.False(kit.Supports(Renewal));
        Assert.Single(kit.SupportedCapabilities);
    }

    [Fact]
    public void RejectsNullInputsAndQuery()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderKitDescriptor(null!, TypeId, []));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderKitDescriptor(KitId, null!, []));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderKitDescriptor(KitId, TypeId, null!));
        var kit = new AuthenticationProviderKitDescriptor(KitId, TypeId, []);
        Assert.Throws<ArgumentNullException>(() => kit.Supports(null!));
    }

    [Fact]
    public void RejectsNullAndDuplicateEntries()
    {
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderKitDescriptor(KitId, TypeId, [null!]));
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderKitDescriptor(KitId, TypeId, [SignIn, new AuthenticationCapabilityId(SignIn.Value)]));
    }

    [Fact]
    public void EnforcesCollectionLimit()
    {
        var ids = Enumerable.Range(0, 129).Select(i => new AuthenticationCapabilityId(FormattableString.Invariant($"cap{i}"))).ToArray();
        var kit = new AuthenticationProviderKitDescriptor(KitId, TypeId, ids.Take(128));
        Assert.Equal(128, kit.SupportedCapabilities.Count);
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderKitDescriptor(KitId, TypeId, ids));
    }

    [Fact]
    public void StopsEnumeratingAtFirstExcessEntry()
    {
        static IEnumerable<AuthenticationCapabilityId> ExcessEntries()
        {
            for (var i = 0; i < 129; i++)
                yield return new AuthenticationCapabilityId(FormattableString.Invariant($"cap{i}"));
            throw new InvalidOperationException("Enumeration should have stopped.");
        }
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderKitDescriptor(KitId, TypeId, ExcessEntries()));
    }

    [Fact]
    public void EmptyAndCustomDeclarationsAreRepresentable()
    {
        Assert.Empty(new AuthenticationProviderKitDescriptor(KitId, TypeId, []).SupportedCapabilities);
        var custom = new AuthenticationCapabilityId("company.unregistered");
        Assert.True(new AuthenticationProviderKitDescriptor(KitId, TypeId, [custom]).Supports(custom));
    }

    [Fact]
    public void SourceMutationCannotChangeSnapshot()
    {
        var source = new List<AuthenticationCapabilityId> { SignIn };
        var kit = new AuthenticationProviderKitDescriptor(KitId, TypeId, source);
        source.Clear();
        source.Add(Renewal);
        Assert.True(kit.Supports(SignIn));
        Assert.False(kit.Supports(Renewal));
        if (kit.SupportedCapabilities is ISet<AuthenticationCapabilityId> mutableView)
            Assert.Throws<NotSupportedException>(() => mutableView.Add(Renewal));
        Assert.False(kit.Supports(Renewal));
    }

    [Fact]
    public void MembershipIsOrderIndependent()
    {
        var first = new AuthenticationProviderKitDescriptor(KitId, TypeId, [SignIn, Renewal]);
        var second = new AuthenticationProviderKitDescriptor(KitId, TypeId, [Renewal, SignIn]);
        Assert.True(first.SupportedCapabilities.SetEquals(second.SupportedCapabilities));
    }
}
