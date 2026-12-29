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
	/// PathfindingMultiStateInfo, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IPathfindingMultiStateInfo
	{
		/// <remarks>
		/// Blob: 'PathfindingBlob' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { ChunkSizes: null, BlobId: "00000000-0000-0000-0000-000000000000", BlobSize: 0 } in Beyond.<br/>
		/// </remarks>
		IPathfindingBlob Blob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubLevelHash: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint SubLevelHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
