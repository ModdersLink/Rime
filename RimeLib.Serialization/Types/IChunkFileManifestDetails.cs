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
	/// ChunkFileManifestDetails, declared in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Madden25, Madden26, Talladega, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IChunkFileManifestDetails
	{
		/// <remarks>
		/// ChunkId: 'Guid' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		Guid ChunkId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixupSize: 'UInt32' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		uint FixupSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSize: 'UInt32' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		uint DataSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
