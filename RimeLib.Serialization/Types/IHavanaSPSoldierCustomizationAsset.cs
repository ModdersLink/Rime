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
	/// HavanaSPSoldierCustomizationAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IHavanaSPSoldierCustomizationAsset :
		IVeniceSoldierCustomizationAsset
	{
		/// <remarks>
		/// SpecializationTable: 'CustomizationTable' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		new ICustomizationTable? SpecializationTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeBlackMarketCustomization: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ExcludeBlackMarketCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
