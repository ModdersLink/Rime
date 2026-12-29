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
	/// UIComponentData, declared in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIComponentData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// ShortName: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string ShortName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSources: 'CString[]' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> DataSources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatesPerSecond: 'Int32' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 30 in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int UpdatesPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateType: 'UIUpdateType' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIUpdateType UpdateType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAllowedSkipFrames: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint MaxAllowedSkipFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
