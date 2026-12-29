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
	/// DeliveryGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeAsset.GameModeType: 4 in Excalibur.<br/>
	/// Default of GameModeAsset.DisplayEventType: 5 in Excalibur.<br/>
	/// Default of GameModeAsset.LocalPlayerStartPosition: 1 in Excalibur.<br/>
	/// Default of GameModeAsset.EnablePlayerVehicleDamage: false in Excalibur.<br/>
	/// Default of GameModeAsset.EnableCops: false in Excalibur.<br/>
	/// Default of GameModeAsset.ShouldBustOnWrecked: false in Excalibur.<br/>
	/// </remarks>
	public interface IDeliveryGameModeAsset :
		IRaceGameModeAsset
	{
		/// <remarks>
		/// ModeDescription: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string ModeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// TimeLimitDifficultyOverrides: 'TimeLimitForDifficulty[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ITimeLimitForDifficulty> TimeLimitDifficultyOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLimit: 'Float32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<float> TimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTimeAFailState: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsTimeAFailState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPlayerEnterCooldown: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool CanPlayerEnterCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
