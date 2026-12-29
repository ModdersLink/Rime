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
	/// LevelTempData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ILevelTempData :
		IAsset
	{
		/// <remarks>
		/// PreloadInfo: 'LevelPreloadInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { PreloadedBlueprintBundles: null, SubLevelPreloadInfoMap: null } in NFS12.<br/>
		/// </remarks>
		ILevelPreloadInfo PreloadInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSubtractingBundles: 'CString[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<string> ChunkSubtractingBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
