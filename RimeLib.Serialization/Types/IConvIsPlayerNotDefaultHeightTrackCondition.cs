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
	/// ConvIsPlayerNotDefaultHeightTrackCondition, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IConvIsPlayerNotDefaultHeightTrackCondition :
		ITimelineTrackDataConditionsBase
	{
		/// <remarks>
		/// PlayerData: 'ConvPlayerLightCommonData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PlayerAssetName: "", PlayerHeight: { AssetRef: null }, DefaultPlayerHeightHumanMale: -1.0 } in Morrison.<br/>
		/// </remarks>
		IConvPlayerLightCommonData PlayerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPlayerHeightHumanMaleTolerance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.01 in Morrison.<br/>
		/// </remarks>
		float DefaultPlayerHeightHumanMaleTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
