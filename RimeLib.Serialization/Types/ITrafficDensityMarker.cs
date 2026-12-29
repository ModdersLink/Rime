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
	/// TrafficDensityMarker, declared in Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter, NFS12.<br/>
	/// Default of AIMarker.Id: 0 in Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ITrafficDensityMarker :
		IAIMarker
	{
		/// <remarks>
		/// ForwardDensity: 'Float32' in Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter, NFS12.<br/>
		/// Default: 0.0 in Jupiter, NFS12.<br/>
		/// </remarks>
		float ForwardDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackwardDensity: 'Float32' in Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter, NFS12.<br/>
		/// Default: 0.0 in Jupiter, NFS12.<br/>
		/// </remarks>
		float BackwardDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
