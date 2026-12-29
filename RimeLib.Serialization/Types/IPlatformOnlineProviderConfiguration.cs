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
	/// PlatformOnlineProviderConfiguration, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IPlatformOnlineProviderConfiguration
	{
		/// <remarks>
		/// SupportedPlatforms: 'GamePlatform[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<GamePlatform> SupportedPlatforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredConfigurations: 'FilteredOnlineProviderConfiguration[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IFilteredOnlineProviderConfiguration> FilteredConfigurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
