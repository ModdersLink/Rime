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
	/// FilteredOnlineProviderConfiguration, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IFilteredOnlineProviderConfiguration
	{
		/// <remarks>
		/// ConfigType: 'OnlineProviderConfigType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2 in Casablanca.<br/>
		/// </remarks>
		OnlineProviderConfigType ConfigType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildType: 'BuildType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 6 in Casablanca.<br/>
		/// </remarks>
		BuildType BuildType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Environments: 'OnlineEnvironment[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<OnlineEnvironment> Environments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BranchNames: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> BranchNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Config: 'OnlineProviderConfiguration' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { ServiceName: "", Client: "", SKU: "", ServerSocketPacketSize: 0 } in Casablanca.<br/>
		/// </remarks>
		IOnlineProviderConfiguration Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
