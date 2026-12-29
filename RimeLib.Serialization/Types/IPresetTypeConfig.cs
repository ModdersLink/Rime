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
	/// PresetTypeConfig, declared in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IPresetTypeConfig
	{
		/// <remarks>
		/// PresetId: 'Int32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int PresetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'CString' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameSid: 'CString' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescSid: 'CString' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string DescSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerType: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ServerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedSettings: 'LockedSettingConfig[]' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ILockedSettingConfig> LockedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformSettings: 'RSPPlatformSetting[]' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IRSPPlatformSetting> PlatformSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Predefined: 'Boolean' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool Predefined
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'GamePlatform[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<GamePlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
