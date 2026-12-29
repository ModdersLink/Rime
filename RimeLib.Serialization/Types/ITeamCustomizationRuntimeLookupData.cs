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
	/// TeamCustomizationRuntimeLookupData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITeamCustomizationRuntimeLookupData :
		IDataContainer
	{
		/// <remarks>
		/// UnitLookupDatas: 'CharacterUnitRuntimeLookupData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICharacterUnitRuntimeLookupData?> UnitLookupDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Customizationlookups: 'CustomizationLookupData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICustomizationLookupData?> Customizationlookups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockLookupDatas: 'UnlockRuntimeLookupData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IUnlockRuntimeLookupData?> UnlockLookupDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
