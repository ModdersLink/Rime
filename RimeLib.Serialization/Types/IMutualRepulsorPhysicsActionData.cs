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
	/// MutualRepulsorPhysicsActionData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IMutualRepulsorPhysicsActionData :
		IPhysicsActionBaseData
	{
		/// <remarks>
		/// SpeedToForceCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve SpeedToForceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToForceCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve DistanceToForceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMultiplier: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 100.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
