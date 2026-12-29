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
	/// UIVehicleMetaData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IUIVehicleMetaData :
		IUIItemMetaData
	{
		/// <remarks>
		/// SpawnScreenImagePath: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string SpawnScreenImagePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDeck: 'ForceCardDeck' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// Default: { LocalizedName: "", Title: "", Cards: null } in Whiteshark.<br/>
		/// </remarks>
		IForceCardDeck VehicleDeck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreboardIcon: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string ScoreboardIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorTargetData: 'UISpectatorTargetMetaData' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { SnappedUpDownRotationOffset: 0.2, HeightOffset: 1.0, MinDistance: 2.0, MaxDistance: 5.0, VehicleWeaponEntry: 0, UseShootSpace: true, Allow1P: true, InterpolatePosition: true } in Whiteshark.<br/>
		/// </remarks>
		IUISpectatorTargetMetaData SpectatorTargetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
