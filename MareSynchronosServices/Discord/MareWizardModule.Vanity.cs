using Discord;
using Discord.Interactions;
using MareSynchronosShared.Services;
using MareSynchronosShared.Utils;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace MareSynchronosServices.Discord;

public partial class MareWizardModule
{
    private readonly Regex _vanityUidRegex = new(@"^[\p{Han}A-Za-z0-9-_]{2,15}$", RegexOptions.Compiled);
    private readonly Regex _vanityGidRegex = new(@"^[\p{Han}A-Za-z0-9-_]{2,15}$", RegexOptions.Compiled);

    [SlashCommand("vanity", "Set a vanity ID or GID")]
    public async Task VanityCommand()
    {
        await DeferAsync();
        var user = (await GetUser()).User;
        var gid = user.GroupId.ToString();
        var uid = user.Id.ToString();

        var eb = new EmbedBuilder()
            .WithColor(Color.Blue)
            .WithTitle("Vanity UID")
            .WithDescription("You can set a vanity ID here" + Environment.NewLine
                + "A vanity ID changes how your ID (or your group's ID) appears to others in groups." + Environment.NewLine + Environment.NewLine
                + "To set a vanity ID, you must meet the following requirements:" + Environment.NewLine
                + "1. Have a linked Discord account." + Environment.NewLine
                + "2. Have one of the following role groups:" + Environment.NewLine
                + "   - **Patreon**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Supporter**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Contributor**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Admin**: Access to set a custom vanity ID." + Environment.NewLine + Environment.NewLine
                + "Your current role group allows setting a vanity ID.");

        await FollowupAsync(embed: eb.Build());
    }

    [ComponentInteraction("wizard-vanity")]
    public async Task VanityStep()
    {
        await DeferAsync();
        var user = (await GetUser()).User;
        var gid = user.GroupId.ToString();
        var uid = user.Id.ToString();

        var eb = new EmbedBuilder()
            .WithColor(Color.Blue)
            .WithTitle("Vanity UID")
            .WithDescription("You can set a vanity ID here" + Environment.NewLine
                + "A vanity ID changes how your ID (or your group's ID) appears to others in groups." + Environment.NewLine + Environment.NewLine
                + "To set a vanity ID, you must meet the following requirements:" + Environment.NewLine
                + "1. Have a linked Discord account." + Environment.NewLine
                + "2. Have one of the following role groups:" + Environment.NewLine
                + "   - **Patreon**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Supporter**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Contributor**: Access to set a custom vanity ID." + Environment.NewLine
                + "   - **Admin**: Access to set a custom vanity ID." + Environment.NewLine + Environment.NewLine
                + "Your current role group allows setting a vanity ID.");

        await FollowupAsync(embed: eb.Build());
    }

    [SlashCommand("setvanityuid", "Set a vanity UID")]
    public async Task SetVanityUidCommand([Summary("uid", "The vanity UID to set")] string desiredVanityUid)
    {
        await DeferAsync();
        var user = (await GetUser()).User;
        var uid = user.Id.ToString();

        var eb = new EmbedBuilder()
            .WithColor(Color.Blue);

        if (!_vanityUidRegex.IsMatch(desiredVanityUid))
        {
            eb.WithTitle("Invalid vanity UID");
            eb.WithDescription("Vanity UID must be 2 to 15 characters long and may contain Chinese characters, letters A-Z, digits 0-9, hyphen (-), and underscore (_).");
            await FollowupAsync(embed: eb.Build());
            return;
        }

        using (var scope = ServiceProvider.CreateScope())
        {
            var vanityService = scope.ServiceProvider.GetRequiredService<VanityService>();
            var result = await vanityService.SetVanityUid(desiredVanityUid, uid);

            if (result == VanitySetResult.Success)
            {
                eb.WithTitle("Successfully set vanity UID");
                eb.WithDescription($"Your UID \"{uid}\" vanity UID was set to \"{desiredVanityUid}\"." + Environment.NewLine + Environment.NewLine
                    + "Reconnect to the Mare server to apply changes.");
            }
            else if (result == VanitySetResult.AlreadyExists)
            {
                eb.WithTitle("Vanity UID already taken");
                eb.WithDescription($"Vanity UID {desiredVanityUid} is already taken. Please choose another.");
            }
            else
            {
                eb.WithTitle("Error");
                eb.WithDescription("An unknown error occurred while setting the vanity UID. Please try again later.");
            }
        }

        await FollowupAsync(embed: eb.Build());
    }

    [SlashCommand("setvanitygid", "Set a vanity GID")]
    public async Task SetVanityGidCommand([Summary("gid", "The vanity GID to set")] string desiredVanityGid)
    {
        await DeferAsync();
        var user = (await GetUser()).User;
        var gid = user.GroupId.ToString();

        var eb = new EmbedBuilder()
            .WithColor(Color.Blue);

        if (!_vanityGidRegex.IsMatch(desiredVanityGid))
        {
            eb.WithTitle("Invalid vanity GID");
            eb.WithDescription("Vanity GID must be 2 to 15 characters long and may contain Chinese characters, letters A-Z, digits 0-9, hyphen (-), and underscore (_).");
            await FollowupAsync(embed: eb.Build());
            return;
        }

        using (var scope = ServiceProvider.CreateScope())
        {
            var vanityService = scope.ServiceProvider.GetRequiredService<VanityService>();
            var result = await vanityService.SetVanityGid(desiredVanityGid, gid);

            if (result == VanitySetResult.Success)
            {
                eb.WithTitle("Successfully set vanity GID");
                eb.WithDescription($"Your GID \"{gid}\" vanity GID was set to \"{desiredVanityGid}\"." + Environment.NewLine + Environment.NewLine
                    + "Reconnect to the Mare server to apply changes.");
            }
            else if (result == VanitySetResult.AlreadyExists)
            {
                eb.WithTitle("Vanity GID already taken");
                eb.WithDescription($"Vanity GID \"{desiredVanityGid}\" is already in use. Please choose another.");
            }
            else
            {
                eb.WithTitle("Error");
                eb.WithDescription("An unknown error occurred while setting the vanity GID. Please try again later.");
            }
        }

        await FollowupAsync(embed: eb.Build());
    }
}