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
	/// ScenarioRoleAsset, declared in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IScenarioRoleAsset :
		IScenarioSchemaEnumDataEntryAsset
	{
		/// <remarks>
		/// BasicFilters: 'AntAsset[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> BasicFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeFilters: 'AntAsset[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> RelativeFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssociatedSlotsMask: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint AssociatedSlotsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractableTypesMask: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint InteractableTypesMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
