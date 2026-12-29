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
	/// OnlineProviderConfigurationList, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface IOnlineProviderConfigurationList
	{
		/// <remarks>
		/// Environment: 'OnlineEnvironment' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		OnlineEnvironment Environment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigurationData: 'OnlineProviderConfiguration[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IOnlineProviderConfiguration> ConfigurationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
