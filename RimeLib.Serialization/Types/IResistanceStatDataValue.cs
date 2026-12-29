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
	/// ResistanceStatDataValue, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IResistanceStatDataValue
	{
		/// <remarks>
		/// ResistanceMultiplierLevelStat: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat ResistanceMultiplierLevelStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResistanceLevelStat: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat ResistanceLevelStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'DamageTypeRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { DamageTypeId: 0 } in Beyond.<br/>
		/// </remarks>
		IDamageTypeRef DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float Resistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResistanceMultiplier: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float ResistanceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
