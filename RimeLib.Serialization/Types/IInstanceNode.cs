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
	/// InstanceNode, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IInstanceNode :
		IUINodeData
	{
		/// <summary>
		/// The type of InstanceNode.UIGraph, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIGraphAsset?: 'UIGraphAsset' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union UIGraphUnion(IUIGraphAsset?, IDataContainer?);

		/// <summary>
		/// The type of InstanceNode.Inputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUINodePort?&gt;: 'UINodePort[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union InputsUnion(IList<IUINodePort?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of InstanceNode.Outputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUINodePort?&gt;: 'UINodePort[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OutputsUnion(IList<IUINodePort?>, IList<IDataContainer?>);

		/// <remarks>
		/// UIGraph: 'UIGraphAsset' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIGraphUnion UIGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inputs: 'UINodePort[]' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		InputsUnion Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outputs: 'UINodePort[]' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		OutputsUnion Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleWithParent: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool BundleWithParent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
