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
	/// BWSavegameCareerMetadata, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWSavegameCareerMetadata :
		IDataContainer
	{
		/// <remarks>
		/// TimestampMs: 'UInt64' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ulong TimestampMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CareerMetadata: 'BWSavegameProjectMetadata' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWSavegameProjectMetadata? CareerMetadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatestSnapshotMetadata: 'BWSavegameProjectMetadata' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWSavegameProjectMetadata? LatestSnapshotMetadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CareerId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint CareerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
