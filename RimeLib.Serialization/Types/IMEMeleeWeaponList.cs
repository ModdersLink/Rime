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
	/// MEMeleeWeaponList, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEMeleeWeaponList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MeleeWeaponList: 'MEMeleeWeaponData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEMeleeWeaponData?> MeleeWeaponList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMeleeWeaponList: 'MEMeleeWeaponData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEMeleeWeaponData?> DebugMeleeWeaponList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugCondition: 'PlotConditionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ConditionSchematic: null, ConditionExpression: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in Contact.<br/>
		/// </remarks>
		IPlotConditionReference DebugCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
