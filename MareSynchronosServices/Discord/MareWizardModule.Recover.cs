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
        private readonly IUserService _userService;

        public MareWizardModule(ILogger<MareWizardModule> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        [Command("recover")]
        public async Task RecoverAsync()
        {
            var embed = new EmbedBuilder()
                .WithColor(Color.Blue)
                .WithDescription("If you've lost your sync key, you can recover it here." + Environment.NewLine + Environment.NewLine
                + "This will attempt to recover your account using your linked Discord account." + Environment.NewLine
                + "Use the selection box below to choose the UID you want to recover." + Environment.NewLine + Environment.NewLine
                + "If you use a vanity UID, the original UID is shown on the second line of account options." + Environment.NewLine
                + "Please make sure your Mare account is not logged in anywhere else before proceeding.");

            await Context.User.SendMessageAsync(embed: embed.Build());

            _logger.LogInformation("Recovery wizard started for {User}", Context.User.Username);
        }

        // ...existing methods...
    }
}