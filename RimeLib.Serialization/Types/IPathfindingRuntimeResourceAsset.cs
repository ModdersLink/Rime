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
	/// PathfindingRuntimeResourceAsset, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IPathfindingRuntimeResourceAsset :
		IAsset
	{
		/// <remarks>
		/// BlobSize: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		uint BlobSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resource: 'ResourceRef' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// </remarks>
		ResourceRef Resource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSizes: 'UInt32[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<uint> ChunkSizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
