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
	/// SettingsRangeConfig, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISettingsRangeConfig
	{
		/// <remarks>
		/// Key: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ranges: 'SettingRange[]' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ISettingRange> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformRanges: 'RSPPlatformSettingRange[]' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IRSPPlatformSettingRange> PlatformRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
