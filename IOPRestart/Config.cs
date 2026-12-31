using System.ComponentModel;
namespace IOPRestart
{
	public class Config
	{
		[Description("Seconds between checks")]
		public float CheckIntervalSeconds { get; set; } = 1f;
		[Description("Seconds after round start before the first check")]
		public float GracePeriodSeconds { get; set; } = 15f;
		[Description("Do not end the round with fewer living players than this")]
		public int MinPlayers { get; set; } = 2;
		[Description("End the round even if living Class-D or Scientists could still escape")]
		public bool EndWhenEscapePossible { get; set; } = true;
	}
}