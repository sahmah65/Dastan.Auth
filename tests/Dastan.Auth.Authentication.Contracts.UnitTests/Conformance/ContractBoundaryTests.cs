using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance;

public sealed class ContractBoundaryTests
{
    [Fact]
    public void IdentityContractsReferenceOnlyPlatformAssemblies()
    {
        var references = typeof(PrincipalReference).Assembly.GetReferencedAssemblies();
        Assert.All(references, reference => Assert.True(IsPlatform(reference.Name), reference.FullName));
    }

    [Fact]
    public void AuthenticationContractsReferenceOnlyPlatformAndIdentityContracts()
    {
        var identityName = typeof(PrincipalReference).Assembly.GetName().Name;
        var references = typeof(AuthenticationInvocationContext).Assembly.GetReferencedAssemblies();
        Assert.Contains(references, reference => reference.Name == identityName);
        Assert.All(references, reference => Assert.True(reference.Name == identityName || IsPlatform(reference.Name), reference.FullName));
    }

    [Fact]
    public void AllSixPortsRemainInterfacesWithCancellationAndTransportNeutralInputs()
    {
        Type[] ports = [typeof(ILocalCredentialSignIn<,,>), typeof(IFederatedInteractiveSignIn<,,,>),
            typeof(IAccessTokenValidator<,>), typeof(ICredentialRenewal<>), typeof(IProviderStepUp<,,>), typeof(IProviderSignOut<,>)];
        Assert.All(ports, port =>
        {
            Assert.True(port.IsInterface);
            Assert.All(port.GetMethods(), method =>
            {
                var parameters = method.GetParameters();
                Assert.Equal(3, parameters.Length);
                Assert.Equal(typeof(AuthenticationInvocationContext), parameters[0].ParameterType);
                Assert.True(parameters[1].ParameterType.IsGenericParameter);
                Assert.Equal(typeof(CancellationToken), parameters[2].ParameterType);
                Assert.Equal(typeof(Task<>), method.ReturnType.GetGenericTypeDefinition());
            });
        });
    }

    private static bool IsPlatform(string? name) => name is "System" or "mscorlib" or "netstandard"
        || (name?.StartsWith("System.", StringComparison.Ordinal) ?? false);
}
