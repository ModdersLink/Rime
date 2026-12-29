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
	/// SpecificWeaponKillData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ISpecificWeaponKillData :
		ISingleModeKillData
	{
		/// <remarks>
		/// WeaponData: 'DataContainer' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IDataContainer? WeaponData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
