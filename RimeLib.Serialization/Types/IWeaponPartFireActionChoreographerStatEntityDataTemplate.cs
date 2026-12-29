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
	/// WeaponPartFireActionChoreographerStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionChoreographerStatEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of WeaponPartFireActionChoreographerStatEntityDataTemplate.FireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionData_Choreographer?: 'FireActionData_Choreographer' from Beyond.<br/>
		/// IDylanFireActionData_Choreographer?: 'DylanFireActionData_Choreographer' from Morrison.<br/>
		/// </remarks>
		public union FireActionDataUnion(IFireActionData_Choreographer?, IDylanFireActionData_Choreographer?);

		/// <remarks>
		/// FireActionData: 'FireActionData_Choreographer' in Beyond, 'DylanFireActionData_Choreographer' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireActionDataUnion FireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFireActionData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
