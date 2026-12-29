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
	/// ClipAssetTrackData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IClipAssetTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// EvalData: 'ClipAssetEvaluatorData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IClipAssetEvaluatorData? EvalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonAsset: 'SkeletonAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISkeletonAsset? SkeletonAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
