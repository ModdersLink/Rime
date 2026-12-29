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
	/// StadiumWeatherData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IStadiumWeatherData :
		IAsset
	{
		/// <summary>
		/// The type of StadiumWeatherData.StadiumId, which differs between games.
		/// </summary>
		/// <remarks>
		/// MainMenuStadiumId: 'MainMenuStadiumId' from FC25.<br/>
		/// int: 'Int32' from FC26.<br/>
		/// </remarks>
		public union StadiumIdUnion(MainMenuStadiumId, int);

		/// <remarks>
		/// fixedWeather: 'FixedWeather' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFixedWeather? fixedWeather
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// timeWeatherEntry: 'TimeWeather[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ITimeWeather?> timeWeatherEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StadiumId: 'MainMenuStadiumId' in FC25, 'Int32' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 408 in FC25, FC26.<br/>
		/// </remarks>
		StadiumIdUnion StadiumId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StadiumVanityItems: 'StadiumVanityItem[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IStadiumVanityItem?> StadiumVanityItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
