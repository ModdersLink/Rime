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
	/// BWDirectionalAbility, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWDirectionalAbility :
		IBWActivatedAbility
	{
		/// <remarks>
		/// Params: 'BWTargetingParams' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { MinDistance: 0.1, MaxDistance: 20.0, TargetingVFX: null } in DAI.<br/>
		/// </remarks>
		IBWTargetingParams Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
