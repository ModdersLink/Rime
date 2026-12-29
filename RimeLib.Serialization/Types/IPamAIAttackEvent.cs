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
	/// PamAIAttackEvent, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamAIAttackEvent
	{
		/// <remarks>
		/// EventHash: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int EventHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filter: 'PamAIAttackEventFilter' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AttackType: -1, AttackDirection: -1, AttackMove: -1, AttackIsFatal: 0, AttackIsFromBehind: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamAIAttackEventFilter Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
