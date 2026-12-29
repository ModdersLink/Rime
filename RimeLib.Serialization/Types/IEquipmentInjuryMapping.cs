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
	/// EquipmentInjuryMapping, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEquipmentInjuryMapping
	{
		/// <remarks>
		/// equipment: 'InjuryEquipment' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { renderPart: null, equipmentName: "", statModifications: null, side: 0, wearAndTearResistancePct: 0.0, reinjurychanceModifier: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IInjuryEquipment equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// injuries: 'InjuryType[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<InjuryType> injuries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
