using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using MareSynchronosServices.Discord.Attributes;
using MareSynchronosServices.Discord.Services;
using MareSynchronosShared.Data;
using MareSynchronosShared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace MareSynchronosServices.Discord;

public partial class MareWizardModule
{
    private readonly ILogger<MareWizardModule> _logger;
    private readonly IServiceProvider _services;
    private readonly IMareDbContextFactory _dbContextFactory;
    private readonly IInteractionService _interactionService;
    private readonly DiscordSocketClient _client;
    private readonly IStringLocalizer<MareWizardModule> _localizer;

    public MareWizardModule(ILogger<MareWizardModule> logger, IServiceProvider services, IMareDbContextFactory dbContextFactory, IInteractionService interactionService, DiscordSocketClient client, IStringLocalizer<MareWizardModule> localizer)
    {
        _logger = logger;
        _services = services;
        _dbContextFactory = dbContextFactory;
        _interactionService = interactionService;
        _client = client;
        _localizer = localizer;
    }

    [SlashCommand("userinfo", "Shows the user information")]
    public async Task UserInfoCommand(ulong? uid = null)
    {
        await DeferAsync(true);

        using var dbContext = _dbContextFactory.CreateDbContext();
        var embed = new EmbedBuilder()
            .WithTitle("User information")
            .WithColor(Color.Blue)
            .WithFooter("Mare Synchronos");

        var dbUser = uid is null ? null : await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UID == uid.Value);
        if (dbUser == null)
        {
            embed.WithDescription("User not found.");
            await FollowupAsync(embed: embed.Build());
            return;
        }

        var groups = await dbContext.Groups.AsNoTracking().Include(g => g.Users).ToListAsync();
        var syncShellUserCount = groups.Sum(g => g.Users.Count);

        var identity = dbUser.DiscordId != null ? $"<@{dbUser.DiscordId}>" : null;

        embed.WithDescription("Here you can see your Mare user information." + Environment.NewLine
            + "This information is linked to your account and used for various features." + Environment.NewLine
            + "Use the selection box below to choose the UID to view." + Environment.NewLine + Environment.NewLine
            + "If you use a vanity UID, the original UID is shown on the second line of account options.");

        embed.AddField("UID", dbUser.UID.ToString());
        if (!string.IsNullOrEmpty(dbUser.Alias))
            embed.AddField("Vanity UID", dbUser.Alias);
        embed.AddField("Last online (local time)", $"<t:{new DateTimeOffset(dbUser.LastLoggedIn.ToUniversalTime()).ToUnixTimeSeconds()}:f>");
        embed.AddField("Last online (UTC)", dbUser.LastLoggedIn.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") + " UTC");
        embed.AddField("Currently online", !string.IsNullOrEmpty(identity) ? identity : "No");
        embed.AddField("Groups joined", dbUser.Groups.Count.ToString());
        embed.AddField("Groups owned", groups.Count(g => g.OwnerId == dbUser.UID).ToString());

        foreach (var group in groups.Where(g => g.OwnerId == dbUser.UID))
        {
            embed.AddField("Owned group " + group.GID + " ,vanity GID", group.Alias);
            embed.AddField("Owned group " + group.GID + " ,user count", syncShellUserCount.ToString());
        }

        await FollowupAsync(embed: embed.Build());
    }
}