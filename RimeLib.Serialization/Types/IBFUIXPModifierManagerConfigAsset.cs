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
	/// BFUIXPModifierManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIXPModifierManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// NewMarkerConfig: 'BFUINewMarkerConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { StorageOptionData: null, MaxNrEntries: 100, IsEnabled: false, _field_0xf7daf570: false, EnableSave: false } in Glacier.<br/>
		/// </remarks>
		IBFUINewMarkerConfig NewMarkerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoosterTypes: 'BFUIXPBoosterType[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIXPBoosterType> BoosterTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierTypes: 'BFUIXPModifierlisttype[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIXPModifierlisttype> ModifierTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
