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
	/// PVZBehaviorActionSequence, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// Default of PVZBehavior.BehaviorIdentifier: -1532958797 in PVZGW2.<br/>
	/// Default of PVZBehavior.Name: "Action Sequence" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZBehaviorActionSequence :
		IPVZBehavior
	{
		/// <remarks>
		/// Actions: 'BehaviorAction[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IBehaviorAction> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
