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
	/// WeaponSoundData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IWeaponSoundData :
		IDataContainer
	{
		/// <remarks>
		/// FirstPersonSoundEvents: 'WeaponSoundEvents' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IWeaponSoundEvents FirstPersonSoundEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdPersonSoundEvents: 'WeaponSoundEvents' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IWeaponSoundEvents ThirdPersonSoundEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
