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
	/// PVZBehaviorCommitSuicide, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of PVZBehavior.BehaviorIdentifier: -796523769 in PVZGW2.<br/>
	/// Default of PVZBehavior.Name: "Commit Suicide" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZBehaviorCommitSuicide :
		IPVZBehavior
	{
		/// <remarks>
		/// Delay: 'FloatProvider' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuicideByUnspawn: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool SuicideByUnspawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
