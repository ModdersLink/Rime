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
	/// WeaponPartFireActionBuckshotStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionBuckshotStatEntityData :
		IWeaponPartFireActionProjectileStatEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireActionBuckshotStatEntityData.BuckshotFireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionData_Buckshot?: 'FireActionData_Buckshot' from Beyond.<br/>
		/// IDylanFireActionData_Buckshot?: 'DylanFireActionData_Buckshot' from Morrison.<br/>
		/// </remarks>
		public union BuckshotFireActionDataUnion(IFireActionData_Buckshot?, IDylanFireActionData_Buckshot?);

		/// <remarks>
		/// BuckshotFireActionData: 'FireActionData_Buckshot' in Beyond, 'DylanFireActionData_Buckshot' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		BuckshotFireActionDataUnion BuckshotFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
