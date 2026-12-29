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
	/// HackerBackDoorTunables, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// Default of HackerTunablesDuration.Duration: 120.0 in Havana.<br/>
	/// </remarks>
	public interface IHackerBackDoorTunables :
		IHackerTunablesDurationMaxInPlay
	{
		/// <remarks>
		/// CaptureTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float CaptureTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
