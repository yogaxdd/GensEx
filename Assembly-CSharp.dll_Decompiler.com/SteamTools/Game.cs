using System.Collections.Generic;
using Heathen.SteamworksIntegration;
using Heathen.SteamworksIntegration.API;
using UnityEngine;

namespace SteamTools;

public static class Game
{
	public static class Stats
	{
		public static StatData AverageSpeed;

		public static StatData FeetTraveled;

		public static StatData MaxFeetTraveled;

		public static StatData NumGames;

		public static StatData NumLosses;

		public static StatData NumWins;

		public static StatData Unused2;

		public static Dictionary<string, StatData> GetMap()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			return new Dictionary<string, StatData>
			{
				{ "AverageSpeed", AverageSpeed },
				{ "FeetTraveled", FeetTraveled },
				{ "MaxFeetTraveled", MaxFeetTraveled },
				{ "NumGames", NumGames },
				{ "NumLosses", NumLosses },
				{ "NumWins", NumWins },
				{ "Unused2", Unused2 }
			};
		}
	}

	public static class Achievements
	{
		public static AchievementData ACH_TRAVEL_FAR_ACCUM;

		public static AchievementData ACH_TRAVEL_FAR_SINGLE;

		public static AchievementData ACH_WIN_100_GAMES;

		public static AchievementData ACH_WIN_ONE_GAME;

		public static AchievementData NEW_ACHIEVEMENT_0_4;

		public static Dictionary<string, AchievementData> GetMap()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			return new Dictionary<string, AchievementData>
			{
				{ "ACH_TRAVEL_FAR_ACCUM", ACH_TRAVEL_FAR_ACCUM },
				{ "ACH_TRAVEL_FAR_SINGLE", ACH_TRAVEL_FAR_SINGLE },
				{ "ACH_WIN_100_GAMES", ACH_WIN_100_GAMES },
				{ "ACH_WIN_ONE_GAME", ACH_WIN_ONE_GAME },
				{ "NEW_ACHIEVEMENT_0_4", NEW_ACHIEVEMENT_0_4 }
			};
		}
	}

	public static class Leaderboards
	{
		public static LeaderboardData Feet_Traveled;

		public static Dictionary<string, LeaderboardData> GetMap()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return new Dictionary<string, LeaderboardData> { { "Feet Traveled", Feet_Traveled } };
		}
	}

	public static class Inputs
	{
		public static class Sets
		{
			public static InputActionSetData menu_controls;

			public static InputActionSetData ship_controls;

			public static Dictionary<string, InputActionSetData> GetMap()
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				return new Dictionary<string, InputActionSetData>
				{
					{ "menu_controls", menu_controls },
					{ "ship_controls", ship_controls }
				};
			}

			public static void Initialise()
			{
			}
		}

		public static class Layers
		{
			public static InputActionSetLayerData thrust_action_layer;

			public static Dictionary<string, InputActionSetLayerData> GetMap()
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				return new Dictionary<string, InputActionSetLayerData> { { "thrust_action_layer", thrust_action_layer } };
			}
		}

		public static class Actions
		{
			public static InputActionData analog_controls;

			public static InputActionData backward_thrust;

			public static InputActionData fire_lasers;

			public static InputActionData forward_thrust;

			public static InputActionData menu_cancel;

			public static InputActionData menu_down;

			public static InputActionData menu_left;

			public static InputActionData menu_right;

			public static InputActionData menu_select;

			public static InputActionData menu_up;

			public static InputActionData pause_menu;

			public static InputActionData turn_left;

			public static InputActionData turn_right;

			public static Dictionary<string, InputActionData> GetMap()
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
				return new Dictionary<string, InputActionData>
				{
					{ "analog_controls", analog_controls },
					{ "backward_thrust", backward_thrust },
					{ "fire_lasers", fire_lasers },
					{ "forward_thrust", forward_thrust },
					{ "menu_cancel", menu_cancel },
					{ "menu_down", menu_down },
					{ "menu_left", menu_left },
					{ "menu_right", menu_right },
					{ "menu_select", menu_select },
					{ "menu_up", menu_up },
					{ "pause_menu", pause_menu },
					{ "turn_left", turn_left },
					{ "turn_right", turn_right }
				};
			}
		}
	}

	public const uint AppId = 4307190u;

	public static SteamGameServerConfiguration ServerConfiguration = new SteamGameServerConfiguration
	{
		autoInitialise = false,
		autoLogon = false,
		ip = 0u,
		gamePort = 0,
		queryPort = 0,
		spectatorPort = 0,
		serverVersion = "",
		usingGameServerAuthApi = false,
		enableHeartbeats = false,
		supportSpectators = false,
		spectatorServerName = "",
		anonymousServerLogin = false,
		gameServerToken = "",
		isPasswordProtected = false,
		serverName = "",
		gameDescription = "",
		gameDirectory = "",
		isDedicated = false,
		maxPlayerCount = 0,
		botPlayerCount = 0,
		mapName = "",
		gameData = "",
		rulePairs = null
	};

	public static void ServerConfigFromIni(string iniData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ServerConfiguration = SteamGameServerConfiguration.ParseIniString(iniData);
	}

	public static void ServerConfigFromJson(string jsonData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ServerConfiguration = JsonUtility.FromJson<SteamGameServerConfiguration>(jsonData);
	}

	public static void Initialise()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)$"Initialising for app {4307190u}");
		Events.OnSteamInitialised += HandleInitialised;
		List<InputActionData> list = new List<InputActionData>();
		Client.Initialise(AppData.op_Implicit(4307190u), list.ToArray());
	}

	private static void HandleInitialised()
	{
		Inputs.Sets.Initialise();
		Dictionary<string, LeaderboardData> map = Leaderboards.GetMap();
		Dictionary<string, InputActionSetData> map2 = Inputs.Sets.GetMap();
		Dictionary<string, InputActionData> map3 = Inputs.Actions.GetMap();
		Interface.RaiseOnReady(map, map2, map3);
	}

	static Game()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
	}
}
