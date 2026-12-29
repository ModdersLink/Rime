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
	/// HasTakenDamageInTime, declared in Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHasTakenDamageInTime :
		IMEBoolProvider,
		IPVZBTreeBoolProvider
	{
		/// <remarks>
		/// DamagePercent: 'Float32' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DamagePercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSince: 'Float32' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TimeSince
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackerEntityFilter: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? AttackerEntityFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
