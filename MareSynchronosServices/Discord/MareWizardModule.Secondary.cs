using Discord;
using Discord.Commands;
using Discord.WebSocket;
using MareSynchronosShared.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MareSynchronosServices.Discord
{
    public class MareWizardModule : ModuleBase<SocketCommandContext>
    {
        private readonly ILogger<MareWizardModule> _logger;
        private readonly IConfigurationService<MareConfiguration> _config;
        private readonly IDiscordUserService _discordUserService;
        private readonly IMareService _mareService;

        public MareWizardModule(ILogger<MareWizardModule> logger, IConfigurationService<MareConfiguration> config, IDiscordUserService discordUserService, IMareService mareService)
        {
            _logger = logger;
            _config = config;
            _discordUserService = discordUserService;
            _mareService = mareService;
        }

        [Command("secondaryuid")]
        public async Task SecondaryUid()
        {
            var user = await _discordUserService.GetUser(Context.User.Id);
            if (user == null)
            {
                await ReplyAsync("User not found.");
                return;
            }

            var secondaryUids = user.SecondaryUids?.Count() ?? 0;
            var maxSecondaryUids = _config.GetValue<int>("MaxSecondaryUids");

            var embed = new EmbedBuilder()
                .WithTitle("Secondary UID Creation")
                .WithColor(Color.Blue)
                .WithDescription("You can create a secondary UID here." + Environment.NewLine + Environment.NewLine
                + "If you want to run multiple clients or give an alt a private identity, create a secondary UID here." + Environment.NewLine + Environment.NewLine
                + $"You currently have {secondaryUids} secondary UIDs; the maximum allowed is 20.");

            await ReplyAsync(embed: embed.Build());
        }

        [Command("createsecuid")]
        public async Task CreateSecUid()
        {
            var user = await _discordUserService.GetUser(Context.User.Id);
            if (user == null)
            {
                await ReplyAsync("User not found.");
                return;
            }

            var secondaryUids = user.SecondaryUids?.Count() ?? 0;
            var maxSecondaryUids = _config.GetValue<int>("MaxSecondaryUids");

            if (secondaryUids >= maxSecondaryUids)
            {
                await ReplyAsync($"You have reached the maximum number of secondary UIDs ({maxSecondaryUids}).");
                return;
            }

            var newUid = Guid.NewGuid().ToString().Substring(0, 8);
            user.SecondaryUids.Add(newUid);

            await _discordUserService.UpdateUser(user);

            var embed = new EmbedBuilder()
                .WithTitle("Secondary UID Created")
                .WithColor(Color.Green)
                .WithDescription("A secondary UID has been created. Enter the following information into Mare's service settings.")
                .AddField("Secondary UID", newUid);

            await ReplyAsync(embed: embed.Build());
        }
    }
}