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
	/// RacePathfindingAsset, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRacePathfindingAsset :
		IAsset
	{
		/// <remarks>
		/// PathfindingGrid: 'RacePathfindingGrid' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { Chunks: { Assets: null, PathfindingStreamChunkGuid: "00000000-0000-0000-0000-000000000000" }, Origin: { x: 0.0, y: 0.0 }, Height: 0, Width: 0, SideLength: 0.0 } in Excalibur, { Chunks: null, Origin: { x: 0.0, y: 0.0 }, SideLength: 0.0, Width: 0, Height: 0 } in Genesis, { Chunks: { Assets: null, PathfindingStreamChunkGuid: "00000000-0000-0000-0000-000000000000" }, Origin: { x: 0.0, y: 0.0 }, SideLength: 0.0, Height: 0, Width: 0 } in Roboto.<br/>
		/// </remarks>
		IRacePathfindingGrid PathfindingGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceNavigationStreamingData: 'Guid' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Excalibur, Roboto.<br/>
		/// </remarks>
		Guid RaceNavigationStreamingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceNavigationStreamingDataSize: 'UInt32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		uint RaceNavigationStreamingDataSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavMeshes: 'NavMeshAsset[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<INavMeshAsset?> NavMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
