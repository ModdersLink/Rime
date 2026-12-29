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
	/// WeaponAsset, declared in Glacier, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, PVZGW3.<br/>
	/// </remarks>
	public interface IWeaponAsset :
		IAntAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WeaponEnum: 'EnumerationEnumeratorPair' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEnumerationEnumeratorPair? WeaponEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponClassEnum: 'EnumerationEnumeratorPair' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEnumerationEnumeratorPair? WeaponClassEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSelectSignal: 'AntAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAntAsset? WeaponSelectSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponClassSelectSignal: 'AntAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAntAsset? WeaponClassSelectSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapons: 'ClipControllerAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IClipControllerAsset?> Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
