using System;
using System.Collections.Generic;
using System.Linq;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using MEC;
using PlayerRoles;
namespace IOPRestart
{
	public class IOPRestart : Plugin<Config>
	{
		private const double EndCooldownSeconds = 6.0;
		private CoroutineHandle _loop;
		private DateTime _lastEndAttempt = DateTime.MinValue;
		public override string Name => "IOPRestart";
		public override string Author => "adasjusk";
		public override Version Version => new Version(3, 0, 0);
		public override Version RequiredApiVersion => new Version(LabApi.Features.LabApiProperties.CompiledVersion);
		public override string Description => "Ends the round when only one class or one allied faction remains.";
		public override void Enable()
		{
			ServerEvents.WaitingForPlayers += StopLoop;
			ServerEvents.RoundStarted += OnRoundStarted;
			ServerEvents.RoundEnded += OnRoundEnded;
			if (Round.IsRoundInProgress)
				OnRoundStarted();
			Logger.Info($"{Name} v{Version} enabled. Checking every {Config.CheckIntervalSeconds}s.");
		}

		public override void Disable()
		{
			ServerEvents.WaitingForPlayers -= StopLoop;
			ServerEvents.RoundStarted -= OnRoundStarted;
			ServerEvents.RoundEnded -= OnRoundEnded;
			StopLoop();
			Logger.Info(Name + " disabled.");
		}

		private void OnRoundStarted()
		{
			StopLoop();
			_loop = Timing.RunCoroutine(MonitorLoop());
		}

		private void OnRoundEnded(RoundEndedEventArgs ev) => StopLoop();
		private void StopLoop() => Timing.KillCoroutines(_loop);
		private IEnumerator<float> MonitorLoop()
		{
			yield return Timing.WaitForSeconds(Math.Max(0f, Config.GracePeriodSeconds));
			while (true)
			{
				try
				{CheckAndEndIfNeeded();}
				catch (Exception ex)
				{Logger.Error($"Round check failed: {ex}");}
				yield return Timing.WaitForSeconds(Math.Max(0.1f, Config.CheckIntervalSeconds));
			}
		}

		private void CheckAndEndIfNeeded()
		{
			if (Round.IsLocked || (DateTime.UtcNow - _lastEndAttempt).TotalSeconds < EndCooldownSeconds)
				return;

			List<Player> alive = Player.List
				.Where(p => p != null && !p.IsHost && !p.IsNpc && !p.IsDummy && p.IsAlive && !p.IsTutorial)
				.ToList();

			if (alive.Count == 0 || alive.Count < Config.MinPlayers)
				return;

			if (!Config.EndWhenEscapePossible && alive.Any(p => p.Role == RoleTypeId.ClassD || p.Role == RoleTypeId.Scientist))
				return;

			List<RoleTypeId> roles = alive.Select(p => p.Role).Distinct().ToList();
			if (roles.Count == 1)
			{
				Logger.Info($"Single class remains ({roles[0]}) with {alive.Count} players, ending round.");
				TryEndRound(roles[0].ToString());
				return;
			}
			List<Faction> factions = alive.Select(p => p.Faction).Distinct().ToList();
			if (factions.Count == 1)
			{
				Logger.Info($"Only faction '{factions[0]}' remains with {alive.Count} players, ending round.");
				TryEndRound(factions[0].ToString());
			}
		}

		public void ForceEndManual(string reason = null)
		{TryEndRound(string.IsNullOrEmpty(reason) ? "manual" : reason);}

		private void TryEndRound(string reason)
		{
			_lastEndAttempt = DateTime.UtcNow;
			try
			{
				if (Round.IsRoundEnded)
					return;
				Round.End(true);
				Logger.Info($"Round end invoked ({reason}).");
			}
			catch (Exception ex)
			{Logger.Error($"Could not end the round: {ex}");}
}	}	}