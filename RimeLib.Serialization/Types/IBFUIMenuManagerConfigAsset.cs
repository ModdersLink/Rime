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
	/// BFUIMenuManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIMenuManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// InteractableSettings: 'InteractableSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InteractableSizeDBDMapping: null, InteractableDBDMapping: null } in Glacier.<br/>
		/// </remarks>
		IInteractableSettings InteractableSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSettings: 'RowSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xc673f310: null, RowTypeDBDMapping: null } in Glacier.<br/>
		/// </remarks>
		IRowSettings RowSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// MenuTypeSettings: 'MenuTypeSetting[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMenuTypeSetting> MenuTypeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewMarkerDBD: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? NewMarkerDBD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictionMapping: 'RestrictionTypeMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IRestrictionTypeMapping> RestrictionMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x556d14b4: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 60.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x556d14b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateFrequency: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 60.0 in Glacier.<br/>
		/// </remarks>
		float UpdateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
