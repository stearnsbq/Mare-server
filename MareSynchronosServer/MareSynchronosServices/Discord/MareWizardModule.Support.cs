using System.Diagnostics;
using Discord;
using Discord.Interactions;
using MareSynchronosShared.Utils.Configuration;
using Microsoft.EntityFrameworkCore;

namespace MareSynchronosServices.Discord;

public partial class MareWizardModule
{
    private static readonly string AfdAddress = "https://ifdian.net/order/create?plan_id={0}&product_type=0&custom_order_id={1}";
    private static readonly string Plan5 = "1319dc64ef6611efac7552540025c377";
    private static readonly string Plan10 = "4c992b16ef6611ef822752540025c377";

    private string GetAddress(string plan)
    {
        return string.Format(AfdAddress, plan, Context.User.Id);
    }

    [ComponentInteraction("wizard-support")]
    public async Task ComponentSupport()
    {
        if (!(await ValidateInteraction().ConfigureAwait(false))) return;

        using var mareDb = await GetDbContext().ConfigureAwait(false);
        EmbedBuilder eb = new();
        eb.WithColor(Color.Gold);
        eb.WithTitle("Supporter Interface");

        ComponentBuilder cb = new();
        cb.WithButton(label:"Donate ¥5", url: GetAddress(Plan5), style: ButtonStyle.Link, emote: new Emoji("💎"));
        cb.WithButton(label:"Donate ¥10", url: GetAddress(Plan10), style: ButtonStyle.Link, emote: new Emoji("💎"));
        cb.WithButton(label: "Refresh", customId: "wizard-support", ButtonStyle.Secondary, new Emoji("🔄"));
        cb.WithButton("Return to main menu", "wizard-home:false", ButtonStyle.Secondary, new Emoji("🏠"), row: 1);

        var user = await mareDb.Supports.AsNoTracking().FirstOrDefaultAsync(x => x.DiscordId == Context.User.Id).ConfigureAwait(false);
        if (user is null)
        {
            eb.WithDescription("No supporter information found. If you believe this is an error, please contact an administrator.");
        }
        else if (user.UserId is not null && user.LastOrder is not null && user.ExpiresAt is not null)
        {
            if (user.ExpiresAt > DateTime.UtcNow)
            {
                await _botServices.UpdateSupporterForUser(Context.User,
                        _mareServicesConfiguration.GetValueOrDefault(nameof(ServicesConfiguration.Supporter),
                            new ulong?()))
                    .ConfigureAwait(false);
            }

            eb.AddField("Support expiry time:",
                $"<t:{new DateTimeOffset(user.ExpiresAt.Value.ToUniversalTime()).ToUnixTimeSeconds()}:f>");
            eb.AddField("Last order number:", $"{user.LastOrder}");
            eb.AddField("Last supporter user ID", $"{user.UserId}");
        }
        else
        {
            eb.WithDescription("Database error, please contact an administrator.");
        }

        await ModifyInteraction(eb, cb).ConfigureAwait(false);
    }

}