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
	/// MiniGameHotSpot_Base, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMiniGameHotSpot_Base :
		IDataContainer
	{
		/// <remarks>
		/// HotSpotName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string HotSpotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionSettings: 'HotSpotPositionSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { RandomOffsetRange: { x: 0.0, y: 0.0, z: 0.0 }, SpawnPositions: null, InitialPositionCoordinateType: 0 } in Madden25, { RandomOffsetRange: { x: 0.0, y: 0.0, z: 0.0 }, PropName: "", SpawnPositions: null, PlayerIndex: -1, InitialPositioningType: 0, PlayerSide: 255 } in Madden26.<br/>
		/// </remarks>
		IHotSpotPositionSettings PositionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpotEnumType: 'MiniGameHotSpotTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		MiniGameHotSpotTypeEnum HotSpotEnumType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
