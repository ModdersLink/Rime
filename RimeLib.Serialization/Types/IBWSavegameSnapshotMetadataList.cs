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
	/// BWSavegameSnapshotMetadataList, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWSavegameSnapshotMetadataList :
		IDataContainer
	{
		/// <remarks>
		/// Snapshots: 'BWSavegameSnapshotMetadata[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWSavegameSnapshotMetadata?> Snapshots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
