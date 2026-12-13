# C4-AUTH-05 — Authentication outcomes and ports

Level: Code (C4) | Status: Proposed | Scope: AUTH1-05 | Owner: Authentication

See [specification](../../../../design/authentication/outcomes-and-ports.md) and [ADR-0025](../../../../adr/ADR-0025-typed-authentication-outcomes-and-ports.md). Generic arguments and nested case classes are abbreviated for readability; the specification defines the exact proposed signatures.

```mermaid
classDiagram
    class VerifiedProviderAssertion {
        +AuthenticationInvocationContext Invocation
        +DateTimeOffset ObservedAtUtc
        +TAssertion Assertion
    }
    class AuthenticationFailure {
        +AuthenticationFailureKind Kind
        +AuthenticationDiagnosticCode Code
    }
    class IdentityVerificationOutcome
    class InteractiveIdentityOutcome
    class InteractionStartOutcome
    class CredentialRenewalOutcome
    class ProviderSignOutOutcome
    class ActorEstablishmentOutcome
    class ILocalCredentialSignIn {
        <<interface>>
        +SignInAsync()
    }
    class IFederatedInteractiveSignIn {
        <<interface>>
        +BeginAsync()
        +CompleteAsync()
    }
    class IAccessTokenValidator {
        <<interface>>
        +ValidateAsync()
    }
    class ICredentialRenewal {
        <<interface>>
        +RenewAsync()
    }
    class IProviderStepUp {
        <<interface>>
        +StepUpAsync()
    }
    class IProviderSignOut {
        <<interface>>
        +SignOutAsync()
    }
    ILocalCredentialSignIn ..> InteractiveIdentityOutcome
    IFederatedInteractiveSignIn ..> InteractionStartOutcome
    IFederatedInteractiveSignIn ..> InteractiveIdentityOutcome
    IAccessTokenValidator ..> IdentityVerificationOutcome
    ICredentialRenewal ..> CredentialRenewalOutcome
    IProviderStepUp ..> InteractiveIdentityOutcome
    IProviderSignOut ..> ProviderSignOutOutcome
    IdentityVerificationOutcome ..> VerifiedProviderAssertion : Verified case
    InteractiveIdentityOutcome ..> VerifiedProviderAssertion : Verified case
    VerifiedProviderAssertion --> AuthenticationInvocationContext
    IdentityVerificationOutcome ..> AuthenticationFailure : Failed case
    InteractiveIdentityOutcome ..> AuthenticationFailure : Failed case
    InteractionStartOutcome ..> AuthenticationFailure : Failed case
    CredentialRenewalOutcome ..> AuthenticationFailure : Failed case
    ProviderSignOutOutcome ..> AuthenticationFailure : Failed case
    ActorEstablishmentOutcome ..> AuthenticationFailure : Failed case
    CredentialRenewalOutcome ..> CredentialRenewalPreparationId : Prepared case
    ActorEstablishmentOutcome ..> AuthenticatedActorContext : Established case
    AuthenticationFailure --> AuthenticationFailureKind
    AuthenticationFailure --> AuthenticationDiagnosticCode
```

All result families retain invocation correlation. Dependencies on failure or success payloads denote alternative cases, not simultaneous fields. Ports do not depend on transport or workflow contracts. Concrete kit payload types are separately owned and reviewed. The diagram is conceptual; no runtime implementations are implied.
