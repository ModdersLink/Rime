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
	/// StateNode, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStateNode :
		IUINodeData
	{
		/// <summary>
		/// The type of StateNode.In, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union InUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of StateNode.Show, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ShowUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of StateNode.Hide, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union HideUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of StateNode.Inputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUINodePort?&gt;: 'UINodePort[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union InputsUnion(IList<IUINodePort?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of StateNode.Outputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUINodePort?&gt;: 'UINodePort[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OutputsUnion(IList<IUINodePort?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of StateNode.Screen, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIViewBaseAsset?: 'UIViewBaseAsset' from Havana, Jupiter, PVZGW2, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IUIScreenAsset?: 'UIScreenAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union ScreenUnion(IUIViewBaseAsset?, IDataContainer?, IUIScreenAsset?);

		/// <remarks>
		/// ScreenPartitionGuid: 'Guid' in DAI, PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, PVZGW1, PVZGW2.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in DAI, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		Guid ScreenPartitionGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'UINodePort' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		InUnion In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Show: 'UINodePort' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		ShowUnion Show
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hide: 'UINodePort' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		HideUnion Hide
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
		/// RenderToRootView: 'Int32' in DAI, Havana, Jupiter, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, Warsaw.<br/>
		/// </remarks>
		int RenderToRootView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderToTexture: 'Boolean' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool RenderToTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Screen: 'UIViewBaseAsset' in Havana, Jupiter, PVZGW2, Warsaw, 'DataContainer' in MOHW, 'UIScreenAsset' in NFS12, Venice.<br/>
		/// Flags: none in Havana, Jupiter, MOHW, NFS12, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		ScreenUnion Screen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Destroy: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? Destroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenLevel: 'UIScreenLevel' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		UIScreenLevel ScreenLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewId: 'LocalPlayerViewId' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		LocalPlayerViewId ViewId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
