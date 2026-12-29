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
	/// WeaponPartFireActionQueryBaseStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionQueryBaseStatEntityData :
		IWeaponPartFireActionBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireActionQueryBaseStatEntityData.QueryFireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionQueryDataBase?: 'FireActionQueryDataBase' from Beyond.<br/>
		/// IDylanFireActionQueryDataBase?: 'DylanFireActionQueryDataBase' from Morrison.<br/>
		/// </remarks>
		public union QueryFireActionDataUnion(IFireActionQueryDataBase?, IDylanFireActionQueryDataBase?);

		/// <remarks>
		/// QueryFireActionData: 'FireActionQueryDataBase' in Beyond, 'DylanFireActionQueryDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		QueryFireActionDataUnion QueryFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
