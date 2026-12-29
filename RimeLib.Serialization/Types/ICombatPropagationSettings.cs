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
	/// CombatPropagationSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICombatPropagationSettings :
		IDataContainer
	{
		/// <remarks>
		/// DefaultSound: 'AISound' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { TemperatureDistance: null, SoundType: 1, Radius: 20.0, OcclusionRadius: 0.05, OcclusionFactor: 1.0, Temperature: 30, Priority: 50, Volume: 50, MaxInvestigators: 1 } in Incom, Walrus.<br/>
		/// </remarks>
		IAISound DefaultSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolatedSound: 'AISound' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { TemperatureDistance: null, SoundType: 1, Radius: 20.0, OcclusionRadius: 0.05, OcclusionFactor: 1.0, Temperature: 30, Priority: 50, Volume: 50, MaxInvestigators: 1 } in Incom, Walrus.<br/>
		/// </remarks>
		IAISound InterpolatedSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationStartTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InterpolationStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InterpolationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
