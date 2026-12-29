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
	/// ChunkFileManifestLoaderEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IChunkFileManifestLoaderEntityData :
		IEntityData
	{
		/// <remarks>
		/// Manifests: 'ChunkFileManifestEntry[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IChunkFileManifestEntry> Manifests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
