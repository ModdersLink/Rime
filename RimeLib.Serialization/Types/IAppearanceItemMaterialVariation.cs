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
	/// AppearanceItemMaterialVariation, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IAppearanceItemMaterialVariation :
		IDataContainer,
		IAppearanceItemOverrideData
	{
		/// <remarks>
		/// OverrideVariation: 'ObjectVariation' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IObjectVariation? OverrideVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
