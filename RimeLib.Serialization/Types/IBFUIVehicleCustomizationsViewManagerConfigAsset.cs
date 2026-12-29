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
	/// BFUIVehicleCustomizationsViewManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIVehicleCustomizationsViewManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// _field_0xca46d98b: 'BFUILoadoutEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TagsCollection: null, LoadoutNameSid: null, PresetNameSid: null } in Glacier.<br/>
		/// </remarks>
		IBFUILoadoutEntry _field_0xca46d98b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Factions: 'FactionId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<FactionId> Factions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCustomizationsDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? VehicleCustomizationsDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCustomizationDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? VehicleCustomizationDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbd9f1909: '_type_0x564abff1[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x564abff1> _field_0xbd9f1909
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCustomizationsSeats: 'BFUIVehicleCustomizationsEntry[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUIVehicleCustomizationsEntry> VehicleCustomizationsSeats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
