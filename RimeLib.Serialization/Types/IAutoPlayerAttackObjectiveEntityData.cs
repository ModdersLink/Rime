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
	/// AutoPlayerAttackObjectiveEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerAttackObjectiveEntityData :
		IAutoPlayerObjectiveEntityData
	{
		/// <summary>
		/// The type of AutoPlayerAttackObjectiveEntityData.Weapon, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// int: 'Int32' from Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		public union WeaponUnion(EntryInputAction, int);

		/// <remarks>
		/// TargetPlayerID: 'UInt32' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		uint TargetPlayerID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, 'Int32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1341426433 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		WeaponUnion Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRandomPathSpread: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseRandomPathSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Targets: 'QueryEntityResult' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IQueryEntityResult Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPlayerId: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		uint TargetPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
