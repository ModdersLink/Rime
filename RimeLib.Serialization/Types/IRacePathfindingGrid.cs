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
	/// RacePathfindingGrid, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRacePathfindingGrid
	{
		/// <summary>
		/// The type of RacePathfindingGrid.Chunks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGridChunkData: 'GridChunkData' from Excalibur, Roboto.<br/>
		/// IList&lt;IGridChunkData&gt;: 'GridChunkData[]' from Genesis.<br/>
		/// </remarks>
		public union ChunksUnion(IGridChunkData, IList<IGridChunkData>);

		/// <remarks>
		/// Chunks: 'GridChunkData' in Excalibur, Roboto, 'GridChunkData[]' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { Assets: null, PathfindingStreamChunkGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur, Roboto.<br/>
		/// </remarks>
		ChunksUnion Chunks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Origin: 'Vec2' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec2 Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideLength: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float SideLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
