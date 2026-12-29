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
	/// ChunkFileCollector, declared in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface IChunkFileCollector :
		IAsset
	{
		/// <remarks>
		/// ParentChunkFileCollector: 'ChunkFileCollector' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		IChunkFileCollector? ParentChunkFileCollector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperBundle: 'CString' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		string SuperBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Manifest: 'ChunkFileManifestDetails' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Talladega, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { ChunkId: "00000000-0000-0000-0000-000000000000", FixupSize: 0, DataSize: 0 } in FC25, FC26, Madden25, Madden26, Talladega, { ChunkId: "00000000-0000-0000-0000-000000000000", DataSize: 0, FixupSize: 0 } in PVZGW3.<br/>
		/// </remarks>
		IChunkFileManifestDetails Manifest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrefetchChunkQueue: 'UInt32' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 5 in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		uint PrefetchChunkQueue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBatchChunkSize: 'UInt32' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1073741824 in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		uint MaxBatchChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// optional: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool optional
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadOnInstallCompleted: 'Boolean' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		bool LoadOnInstallCompleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
