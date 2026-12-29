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
	/// BT_CheckSharedCooldown, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBT_CheckSharedCooldown :
		IBTEvalFunc
	{
		/// <remarks>
		/// CooldownId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int CooldownId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAbilitySafety: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool UseAbilitySafety
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
