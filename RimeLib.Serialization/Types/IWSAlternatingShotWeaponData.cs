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
	/// WSAlternatingShotWeaponData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSAlternatingShotWeaponData :
		IBlasterWeaponData
	{
		/// <remarks>
		/// VisualProjectileMuzzleBones: 'GameplayBones[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<GameplayBones> VisualProjectileMuzzleBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
