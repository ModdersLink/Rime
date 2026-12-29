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
	/// MarkerFileDataAsset, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IMarkerFileDataAsset :
		IAsset
	{
		/// <remarks>
		/// MarkerType: 'MarkerFileType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		MarkerFileType MarkerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumMarkers: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint NumMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerFileGuid: 'Guid' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12.<br/>
		/// </remarks>
		Guid MarkerFileGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerFileSize: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint MarkerFileSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
