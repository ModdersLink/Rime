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
	/// PlaygroupObjectiveInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IPlaygroupObjectiveInfo :
		IAsset
	{
		/// <remarks>
		/// PlaygroupObjectives: 'PlaygroupObjective[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IPlaygroupObjective?> PlaygroupObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XPCategory: 'XPBonusCategory' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IXPBonusCategory? XPCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
