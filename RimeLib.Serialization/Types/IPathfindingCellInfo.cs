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
	/// PathfindingCellInfo, declared in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPathfindingCellInfo
	{
		/// <remarks>
		/// Bounds: 'AxisAlignedBox' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { min: { x: 0.0, y: 0.0, z: 0.0 }, max: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, DAI, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, { Min: { x: 0.0, y: 0.0, z: 0.0 }, Max: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Min: { X: 0.0, Y: 0.0, Z: 0.0 }, Max: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IAxisAlignedBox Bounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blob: 'PathfindingBlob' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { ChunkSizes: null, BlobId: "00000000-0000-0000-0000-000000000000", BlobSize: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, { BlobId: "00000000-0000-0000-0000-000000000000", BlobSize: 0, ChunkSizes: null } in Contact.<br/>
		/// </remarks>
		IPathfindingBlob Blob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildrenIndices: 'Int32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<int> ChildrenIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blobs: 'PathfindingBlob[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPathfindingBlob> Blobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
