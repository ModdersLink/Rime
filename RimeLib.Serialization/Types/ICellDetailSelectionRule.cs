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
	/// CellDetailSelectionRule, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface ICellDetailSelectionRule :
		IPackagingRule
	{
		/// <remarks>
		/// Detail: 'PackagingDetailLevel' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		PackagingDetailLevel Detail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailInfoWin32: 'PackagingDetailInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MipsToSkip: 0, LodsToSkip: 0, LodsToInclude: -1, IncludeAnimation: false, IncludeMeshes: true, IncludeSounds: false, IncludeTextures: true, IgnoreBundle: false } in NFS12.<br/>
		/// </remarks>
		IPackagingDetailInfo DetailInfoWin32
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailInfoPS3: 'PackagingDetailInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MipsToSkip: 0, LodsToSkip: 0, LodsToInclude: -1, IncludeAnimation: false, IncludeMeshes: true, IncludeSounds: false, IncludeTextures: true, IgnoreBundle: false } in NFS12.<br/>
		/// </remarks>
		IPackagingDetailInfo DetailInfoPS3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailInfoXenon: 'PackagingDetailInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MipsToSkip: 0, LodsToSkip: 0, LodsToInclude: -1, IncludeAnimation: false, IncludeMeshes: true, IncludeSounds: false, IncludeTextures: true, IgnoreBundle: false } in NFS12.<br/>
		/// </remarks>
		IPackagingDetailInfo DetailInfoXenon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
