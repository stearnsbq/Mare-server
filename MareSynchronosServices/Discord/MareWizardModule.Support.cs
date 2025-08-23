using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using MareSynchronosShared.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace MareSynchronosServices.Discord;

public class MareWizardModule : InteractionModuleBase<SocketInteractionContext>
{
    private ILogger<MareWizardModule> Logger { get; }
    private IServiceScopeFactory ScopeFactory { get; }
    private IConfigurationService<MareSynchronosShared.Utils.Configuration.MareConfigurationBase> Configuration { get; }

    public MareWizardModule(ILogger<MareWizardModule> logger, IServiceScopeFactory scopeFactory, IConfigurationService<MareSynchronosShared.Utils.Configuration.MareConfigurationBase> configuration)
    {
        Logger = logger;
        ScopeFactory = scopeFactory;
        Configuration = configuration;
    }

    [ComponentInteraction("wizard-support")]
    public async Task Support()
    {
        using var scope = ScopeFactory.CreateScope();
        var userService = scope.ServiceProvider.GetRequiredService<UserService>();
        var user = await userService.GetUser(Context.User.Id);
        var eb = new EmbedBuilder()
            .WithColor(Color.Blue)
            .WithTitle("Supporter Interface")
            .WithFooter("Mare Synchronos | Supporter Interface", Context.Client.CurrentUser.GetAvatarUrl())
            .WithCurrentTimestamp();

        if (user == null)
        {
            eb.WithDescription("No sponsorship information found; if you have questions please contact an administrator.");
            await Context.Interaction.UpdateAsync(msg => { msg.Embed = eb.Build(); msg.Components = new ComponentBuilder().Build(); });
            return;
        }

        var cb = new ComponentBuilder()
            .WithStyle(ButtonStyle.Primary)
            .WithDisabled(false)
            .WithEmoji(new Emoji("💎"));

        if (user.PlanTier == 0)
        {
            cb.WithButton(label: "Donate $5", url: GetAddress(Plan5), style: ButtonStyle.Link, emote: new Emoji("💎"));
            cb.WithButton(label: "Donate $10", url: GetAddress(Plan10), style: ButtonStyle.Link, emote: new Emoji("💎"));
            cb.WithButton(label: "Donate $20", url: GetAddress(Plan20), style: ButtonStyle.Link, emote: new Emoji("💎"));
            cb.WithButton(label: "Donate $50", url: GetAddress(Plan50), style: ButtonStyle.Link, emote: new Emoji("💎"));
        }
        else
        {
            eb.AddField("Current Plan:", $"{user.PlanTier} - {user.PlanName}");
            eb.AddField("Sponsorship expiration:", $"<t:{user.ExpirationDate.ToUnixTimeSeconds()}:f> (<t:{user.ExpirationDate.ToUnixTimeSeconds()}:R>)");
            eb.AddField("Most recent donation order number:", $"{user.LastOrder}");
            eb.AddField("Most recent sponsor user ID", $"{user.UserId}");
            cb.WithButton(label: "Refresh", customId: "wizard-support", ButtonStyle.Secondary, new Emoji("🔄"));
        }

        eb.WithDescription("Thank you for supporting Mare Synchronos! Your contributions help us keep the service running and improve the experience for everyone.");

        await Context.Interaction.UpdateAsync(msg => { msg.Embed = eb.Build(); msg.Components = cb.Build(); });
    }

    private string GetAddress(string plan)
    {
        return Configuration.GetValue<string>($"Support:{plan}:Address");
    }
}