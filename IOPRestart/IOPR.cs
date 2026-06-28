using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using PlayerRoles;
namespace IOPRestart
{
	public class IOPRestart : Plugin<IOPRestart>
	{
		private CancellationTokenSource _cts;
		private Task _loopTask;
		private readonly TimeSpan _tick = TimeSpan.FromSeconds(1.0);
		private readonly TimeSpan _endCooldown = TimeSpan.FromSeconds(6.0);
		private readonly TimeSpan _gracePeriod = TimeSpan.FromSeconds(15.0);
		private DateTime _lastEndAttempt = DateTime.MinValue;
		private DateTime _roundStartTime = DateTime.MinValue;
		private bool _endingInProgress;
		private bool _isRoundActive;
		private const int MinPlayersToEnd = 2;
		public override string Name => "IOPRestart";
		public override string Author => "adasjusk";
		public override Version Version => new Version(2, 0, 0);
		public override Version RequiredApiVersion => new Version(1, 1, 7);
		public override string Description => "Ends the round when only one class or one allied faction remains.";
		public override void Enable()
		{
			ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
			ServerEvents.RoundStarted += OnRoundStarted;
			ServerEvents.RoundEnded += OnRoundEnded;
			_cts = new CancellationTokenSource();
			_loopTask = Task.Run(() => MonitorLoop(_cts.Token), _cts.Token);
			Console.WriteLine($"{Name} v{Version} enabled. Polling every {_tick.TotalSeconds}s.");
		}

		public override void Disable()
		{
			ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
			ServerEvents.RoundStarted -= OnRoundStarted;
			ServerEvents.RoundEnded -= OnRoundEnded;
			try
			{
				_cts?.Cancel();
				_loopTask?.Wait(1500);
			}
			catch
			{
			}
			finally
			{
				_cts?.Dispose();
				_cts = null;
				_loopTask = null;
			}
			Console.WriteLine(Name + " disabled.");
		}

		private void OnWaitingForPlayers()
		{
			_isRoundActive = false;
		}
		private void OnRoundStarted()
		{
			_isRoundActive = true;
			_roundStartTime = DateTime.UtcNow;
		}
		private void OnRoundEnded(LabApi.Events.Arguments.ServerEvents.RoundEndedEventArgs ev)
		{
			_isRoundActive = false;
		}
		private async Task MonitorLoop(CancellationToken ct)
		{
			while (!ct.IsCancellationRequested)
			{
				try
				{
					if (_isRoundActive)
					{
						CheckAndEndIfNeeded();
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine($"[{Name}] MonitorLoop error: {ex}");
				}
				try
				{
					await Task.Delay(_tick, ct);
				}
				catch
				{
					break;
				}
			}
		}

		private void CheckAndEndIfNeeded()
		{
			if (_endingInProgress
				|| DateTime.UtcNow - _lastEndAttempt < _endCooldown
				|| DateTime.UtcNow - _roundStartTime < _gracePeriod)
			{
				return;
			}

			// count live
			List<Player> alive = Player.List
				.Where(p => p != null && p.IsAlive && p.Role != RoleTypeId.Spectator)
				.ToList();

			if (alive.Count < MinPlayersToEnd)
			{
				return;
			}

			// one class left
			List<RoleTypeId> roles = alive.Select(p => p.Role).Distinct().ToList();
			if (roles.Count == 1)
			{
				Console.WriteLine($"[{Name}] single class remains ({roles[0]}) with {alive.Count} players -> ending round.");
				TryEndRound(roles[0].ToString());
				return;
			}
			List<Faction> factions = alive.Select(p => p.Faction).Distinct().ToList();
			if (factions.Count == 1)
			{
				Console.WriteLine($"[{Name}] only faction '{factions[0]}' remains with {alive.Count} players -> ending round.");
				TryEndRound(factions[0].ToString());
			}
		}
		public void ForceEndManual(string reason = null)
		{
			TryEndRound(string.IsNullOrEmpty(reason) ? "manual" : reason);
		}
		private void TryEndRound(string reason)
		{
			_lastEndAttempt = DateTime.UtcNow;
			_endingInProgress = true;
			try
			{
				if (!Round.IsRoundEnded)
				{
					Round.End(true);
					Console.WriteLine($"[{Name}] Round end invoked ({reason}).");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[{Name}] TryEndRound exception: {ex}");
			}
			finally
			{
				_endingInProgress = false;
}	}	}	}