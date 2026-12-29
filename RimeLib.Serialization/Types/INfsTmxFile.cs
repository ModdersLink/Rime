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
	/// NfsTmxFile, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INfsTmxFile :
		IDataContainer
	{
		/// <remarks>
		/// DataChunk: 'SoundDataChunk' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ChunkId: "00000000-0000-0000-0000-000000000000", ChunkSize: 0 } in NFS12.<br/>
		/// </remarks>
		ISoundDataChunk DataChunk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
