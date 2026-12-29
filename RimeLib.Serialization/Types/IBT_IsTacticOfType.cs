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
	/// BT_IsTacticOfType, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IBT_IsTacticOfType :
		IBTEvalFunc
	{
		/// <remarks>
		/// Tactic: 'ETacticType' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1 in PVZGW1.<br/>
		/// </remarks>
		ETacticType Tactic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
