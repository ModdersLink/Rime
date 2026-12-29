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
	/// UIStateAsset, declared in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIStateAsset :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of UIStateAsset.UIComponents, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIComponentData?&gt;: 'UIComponentData[]' from Casablanca, DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union UIComponentsUnion(IList<IUIComponentData?>, IList<IDataContainer?>);

		/// <remarks>
		/// UIComponents: 'UIComponentData[]' in Casablanca, DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIComponentsUnion UIComponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateName: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string StateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatePath: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string StatePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionscriptNames: 'CString[]' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> ActionscriptNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Watermark: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? Watermark
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionscriptLibraries: 'UIAsset[]' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IList<IUIAsset?> ActionscriptLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
