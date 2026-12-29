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
	/// DragRaceGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of CheckpointGameModeAsset.RenderOnlyLastCheckpoint: true in Excalibur.<br/>
	/// Default of CheckpointGameModeAsset.UsePerfectStartLongitudinalBoost: true in Excalibur.<br/>
	/// Default of CheckpointGameModeAsset.UseTyreWarmUpState: true in Excalibur.<br/>
	/// Default of GameModeAsset.GameModeType: 15 in Excalibur.<br/>
	/// Default of GameModeAsset.DisplayEventType: 21 in Excalibur.<br/>
	/// Default of GameModeAsset.LocalPlayerStartPosition: 1 in Excalibur.<br/>
	/// Default of GameModeAsset.ValidateStartingGrid: false in Excalibur.<br/>
	/// </remarks>
	public interface IDragRaceGameModeAsset :
		IRaceGameModeAsset
	{
		/// <remarks>
		/// DragLanes: 'DragLaneData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IDragLaneData> DragLanes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingGeneratedFallbackData: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UsingGeneratedFallbackData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
