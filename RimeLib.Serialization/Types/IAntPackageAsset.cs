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
	/// AntPackageAsset, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAntPackageAsset :
		IAsset
	{
		/// <remarks>
		/// Win32FileName: 'CString' in MOHW, NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "" in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		string Win32FileName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XePs3FileName: 'CString' in MOHW, NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "" in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		string XePs3FileName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackagingType: 'AntPackagingType' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		AntPackagingType PackagingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingGuid: 'Guid' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12, Venice.<br/>
		/// </remarks>
		Guid StreamingGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSize: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint ChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackageId: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int PackageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectId: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int ProjectId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
