namespace Template.BlazorServer.Host.Application.Identity;

using Microsoft.AspNetCore.Identity;

public sealed class ApplicationUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        if (!String.IsNullOrEmpty(user.DisplayName))
        {
            identity.AddClaim(new Claim(ApplicationClaimTypes.DisplayName, user.DisplayName));
        }

        return identity;
    }
}
