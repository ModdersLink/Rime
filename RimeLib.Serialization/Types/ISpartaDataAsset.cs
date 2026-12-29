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
	/// SpartaDataAsset, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISpartaDataAsset :
		IAsset
	{
		/// <remarks>
		/// ChunkGuid: 'Guid' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		Guid ChunkGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offsets: 'OffsetInfo[]' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IOffsetInfo> Offsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSize: 'UInt32' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPath: 'CString' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		string LocalPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
