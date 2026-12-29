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
	/// AdditionalAbilityEIAddInData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAdditionalAbilityEIAddInData :
		IEIAddInData
	{
		/// <remarks>
		/// AdditionalAbilities: 'PlayerAbilityAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPlayerAbilityAsset?> AdditionalAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
