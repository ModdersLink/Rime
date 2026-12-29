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
	/// DeliverySprintGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of SprintGameModeAsset.UseEndLocation: true in Excalibur.<br/>
	/// Default of SprintGameModeAsset.ShouldUseDNFCountdown: false in Excalibur.<br/>
	/// Default of SprintGameModeAsset.TeleportPlayersToStartGrid: true in Excalibur.<br/>
	/// Default of SprintGameModeAsset.EnableSatnavRoute: false in Excalibur.<br/>
	/// Default of GameModeAsset.GameModeType: 10 in Excalibur.<br/>
	/// Default of GameModeAsset.DisplayEventType: 4 in Excalibur.<br/>
	/// </remarks>
	public interface IDeliverySprintGameModeAsset :
		ISprintGameModeAsset
	{
		/// <remarks>
		/// DeliverySettings: 'SharedDeliverySettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISharedDeliverySettings? DeliverySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rival: 'RivalDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalDefinition? Rival
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassengerWantedLevel: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1.0 in Excalibur.<br/>
		/// </remarks>
		float PassengerWantedLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayers: 'UInt8' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		byte MaxPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
