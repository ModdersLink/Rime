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
	/// TrafficSpeedMarker, declared in Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter, NFS12.<br/>
	/// Default of AIMarker.Id: 1 in Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ITrafficSpeedMarker :
		IAIMarker
	{
		/// <remarks>
		/// Speed: 'Float32' in Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter, NFS12.<br/>
		/// Default: 0.0 in Jupiter, NFS12.<br/>
		/// </remarks>
		float Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
