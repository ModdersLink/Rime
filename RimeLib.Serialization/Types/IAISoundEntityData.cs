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
	/// AISoundEntityData, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAISoundEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// SoundParams: 'AISound' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { TemperatureDistance: null, SoundType: 1, Radius: 20.0, OcclusionRadius: 0.05, OcclusionFactor: 1.0, Temperature: 30, Priority: 50, Volume: 50, MaxInvestigators: 1 } in Incom, Walrus, { SoundType: 1, Radius: 20.0, Priority: 50, Volume: 50, MaxInvestigators: 1 } in Tunguska.<br/>
		/// </remarks>
		IAISound SoundParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendOnce: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool SendOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
