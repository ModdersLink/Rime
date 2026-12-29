///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// HotPursuitGameModePlaylistAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModePlaylistAsset.PlaylistType: 5 in Excalibur.<br/>
	/// Default of GameModePlaylistAsset.LobbyType: 1 in Excalibur.<br/>
	/// Default of GameModePlaylistAsset.RecreateSpatialsOnGameModeLaunch: true in Excalibur.<br/>
	/// Default of GameModePlaylistAsset.EnablePreIntroState: true in Excalibur.<br/>
	/// </remarks>
	public interface IHotPursuitGameModePlaylistAsset :
		IGameModePlaylistAsset
	{
		/// <remarks>
		/// CopLoanerVehicle: 'RaceVehicleItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRaceVehicleItemData? CopLoanerVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopTeamSwitchTargetVehicle: 'RaceVehicleItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRaceVehicleItemData? CopTeamSwitchTargetVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopLoanerVehicleTemplate: 'TemplateItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ITemplateItemData? CopLoanerVehicleTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopLoanerVehiclePerformanceTier: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float CopLoanerVehiclePerformanceTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
