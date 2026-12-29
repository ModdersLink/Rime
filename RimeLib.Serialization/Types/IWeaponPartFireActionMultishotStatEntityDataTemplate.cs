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
	/// WeaponPartFireActionMultishotStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionMultishotStatEntityDataTemplate :
		IWeaponPartFireActionProjectileStatEntityDataTemplate
	{
		/// <summary>
		/// The type of WeaponPartFireActionMultishotStatEntityDataTemplate.MultishotFireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionData_Multishot?: 'FireActionData_Multishot' from Beyond.<br/>
		/// IDylanFireActionData_Multishot?: 'DylanFireActionData_Multishot' from Morrison.<br/>
		/// </remarks>
		public union MultishotFireActionDataUnion(IFireActionData_Multishot?, IDylanFireActionData_Multishot?);

		/// <remarks>
		/// MultishotFireActionData: 'FireActionData_Multishot' in Beyond, 'DylanFireActionData_Multishot' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		MultishotFireActionDataUnion MultishotFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMultishotFireActionData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasMultishotFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
