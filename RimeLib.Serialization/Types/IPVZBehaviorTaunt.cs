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
	/// PVZBehaviorTaunt, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of PVZBehavior.BehaviorIdentifier: -99501880 in PVZGW2.<br/>
	/// Default of PVZBehavior.Name: "Taunt" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZBehaviorTaunt :
		IPVZBehavior
	{
		/// <remarks>
		/// Taunt: 'ETauntType' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 4 in PVZGW2.<br/>
		/// </remarks>
		ETauntType Taunt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TauntIndex: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int TauntIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseIdleAnimations: 'YesNoDontCare' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		YesNoDontCare UseIdleAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
