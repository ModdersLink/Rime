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
	/// BFUICategoryData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBFUICategoryData :
		IDataContainer
	{
		/// <remarks>
		/// AllAbilities: 'BFUIAbilityData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUIAbilityData?> AllAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityCategoryId: 'PlayerAbilityCategoryId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCategoryId? AbilityCategoryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentAbility: 'BFUIAbilityData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIAbilityData? CurrentAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
