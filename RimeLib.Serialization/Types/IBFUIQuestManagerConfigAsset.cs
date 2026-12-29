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
	/// BFUIQuestManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIQuestManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AssignmentConfig: 'BFUIAssignmentConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Sections: null, SeasonalHardwareSections: null, SeasonalAssignments: null, SPSections: null, _field_0xb1a0df0f: false } in Glacier.<br/>
		/// </remarks>
		IBFUIAssignmentConfig AssignmentConfig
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
		/// TrackableGroups: 'AwardGroup[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<AwardGroup> TrackableGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingProviderBinding: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? TrackingProviderBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x93ac40cb: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? _field_0x93ac40cb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StorageOptionData: 'ProfileOptionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionData? StorageOptionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconData: '_type_0x5418c6d0' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x5418c6d0? IconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNrEntries: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10 in Glacier.<br/>
		/// </remarks>
		int MaxNrEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOnlyTrackableGroups: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseOnlyTrackableGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSave: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnableSave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
