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
	/// AimingPenalty, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IAimingPenalty
	{
		/// <remarks>
		/// Move: 'FaithMove' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IFaithMove Move
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'FaithDamageType' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IFaithDamageType DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeBetweenUses: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 4.0 in Pamplona.<br/>
		/// </remarks>
		float MinTimeBetweenUses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimePenalty: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 2.0 in Pamplona.<br/>
		/// </remarks>
		float TimePenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
