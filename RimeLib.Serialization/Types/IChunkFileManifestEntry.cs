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
	/// ChunkFileManifestEntry, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IChunkFileManifestEntry
	{
		/// <remarks>
		/// ManifestEntry: 'ChunkFileCollector' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IChunkFileCollector? ManifestEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortBehavior: 'ChunkFileManifestSortBehavior' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		ChunkFileManifestSortBehavior SortBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
