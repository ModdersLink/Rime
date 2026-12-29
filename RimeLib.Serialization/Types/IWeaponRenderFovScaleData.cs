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
	/// WeaponRenderFovScaleData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IWeaponRenderFovScaleData :
		IGameDataContainer
	{
		/// <remarks>
		/// Multipliers: 'Float32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<float> Multipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileOption: 'ProfileOptionDataEnum' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataEnum? ProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
