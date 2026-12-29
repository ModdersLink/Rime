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
	/// WeatheringComponentData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWeatheringComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OutputPropertyIds: 'Int32[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<int> OutputPropertyIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOutputPropertyIds: 'Int32[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<int> TargetOutputPropertyIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideEvents: 'WeatheringOverrideEvent[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IWeatheringOverrideEvent> OverrideEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTerrainThreshold: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DistanceToTerrainThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoEnable: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AutoEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
