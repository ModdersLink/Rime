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
	/// ElementalDamageData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IElementalDamageData
	{
		/// <remarks>
		/// ResistanceNegation: 'StatFloat' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFloat ResistanceNegation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'StatFloat' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 1.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFloat Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
