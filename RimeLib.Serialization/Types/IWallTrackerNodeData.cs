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
	/// WallTrackerNodeData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IWallTrackerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Outputs: 'WallTrackerOutputData[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IWallTrackerOutputData?> Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttenuationCurve: 'AudioCurve' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { Points: null, CurveType: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioCurve AttenuationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayCurve: 'AudioCurve' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { Points: null, CurveType: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioCurve DelayCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 2.5 in Genesis, Jupiter.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainLevelLerp: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.2 in Genesis, Jupiter.<br/>
		/// </remarks>
		float MainLevelLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationLerp: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.2 in Genesis, Jupiter.<br/>
		/// </remarks>
		float OrientationLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayLerp: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.01 in Genesis, Jupiter.<br/>
		/// </remarks>
		float DelayLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMaster: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: false in Genesis, Jupiter.<br/>
		/// </remarks>
		bool IsMaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
