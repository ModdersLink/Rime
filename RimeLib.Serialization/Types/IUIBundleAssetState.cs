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
	/// UIBundleAssetState, declared in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIBundleAssetState
	{
		/// <remarks>
		/// StateName: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string StateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIState: 'UIState' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 10 in Casablanca, DAI, 12 in Havana, Jupiter, NFS12, Venice, Warsaw, 19 in PVZGW1, 7 in PVZGW2.<br/>
		/// </remarks>
		UIState UIState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatePath: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string StatePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlePath: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string BundlePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceBundleName: 'CString' in Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string ResourceBundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'UIStateAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IUIStateAsset? State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceBundlePath: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string ResourceBundlePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
