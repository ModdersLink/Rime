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
	/// HandlingTuningEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IHandlingTuningEntityData :
		IMenuPanelItemProviderEntityData,
		IEntityData
	{
		/// <remarks>
		/// DriftGripTuningUIMetadata: 'DriftGripTuningUIMetadata' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { DescriptionStringId: "", RightLabelStringId: "", Blueprint: null, TitleStringId: "", LeftLabelStringId: "" } in Excalibur.<br/>
		/// </remarks>
		IDriftGripTuningUIMetadata DriftGripTuningUIMetadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintOverridesSoA: 'HandlingTuningBlueprintOverridesSoA' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { ItemDataIds: null, Blueprints: null } in Excalibur.<br/>
		/// </remarks>
		IHandlingTuningBlueprintOverridesSoA BlueprintOverridesSoA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TuningSwitchBlueprint: 'RimeWidgetBlueprint' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? TuningSwitchBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'TuningCategory' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 1 in Excalibur, Roboto.<br/>
		/// </remarks>
		TuningCategory Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TuningCategoryToDescriptionIdMappings: 'TuningCategoryToDescriptionIdMapping[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ITuningCategoryToDescriptionIdMapping> TuningCategoryToDescriptionIdMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
