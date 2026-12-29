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
	/// UIItemScreenAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIItemScreenAsset :
		IUILocalizedScreenAsset
	{
		/// <remarks>
		/// MaterialLabels: 'UIItemMaterialTypeLocalizationData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIItemMaterialTypeLocalizationData> MaterialLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTypeLabels: 'UIItemDamageTypeLocalizationData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIItemDamageTypeLocalizationData> DamageTypeLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
