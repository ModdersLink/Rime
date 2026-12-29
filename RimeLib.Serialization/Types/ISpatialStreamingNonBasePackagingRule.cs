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
	/// SpatialStreamingNonBasePackagingRule, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ISpatialStreamingNonBasePackagingRule :
		IPackagingCellData
	{
		/// <remarks>
		/// Lod: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint Lod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailInfo: 'PackagingDetailInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MipsToSkip: 0, LodsToSkip: 0, LodsToInclude: -1, IncludeAnimation: false, IncludeMeshes: true, IncludeSounds: false, IncludeTextures: true, IgnoreBundle: false } in NFS12.<br/>
		/// </remarks>
		IPackagingDetailInfo DetailInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlingSetKey: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint BundlingSetKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlingLoadSetInfos: 'SpatialStreamingBundlingLoadSetInfo[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ISpatialStreamingBundlingLoadSetInfo> BundlingLoadSetInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
