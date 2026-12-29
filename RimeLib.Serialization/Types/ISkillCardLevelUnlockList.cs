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
	/// SkillCardLevelUnlockList, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface ISkillCardLevelUnlockList :
		ISkillCardLevelList
	{
		/// <remarks>
		/// Unlock: 'UnlockAssetBase[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
