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
	/// WeatherSequencerEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeatherSequencerEntityData :
		IEntityData
	{
		/// <remarks>
		/// LevelSetup: 'WSLevelSetup' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IWSLevelSetup? LevelSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputPropertyHashes: 'Int32[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> OutputPropertyHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WSFloatVariables: 'WSFloatVariable[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWSFloatVariable?> WSFloatVariables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WSIntVariables: 'WSIntVariable[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWSIntVariable?> WSIntVariables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WSBoolVariables: 'WSBoolVariable[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWSBoolVariable?> WSBoolVariables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeTimeOverride: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1.0 in Kingston.<br/>
		/// </remarks>
		float FadeTimeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
