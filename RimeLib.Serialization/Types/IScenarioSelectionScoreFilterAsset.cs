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
	/// ScenarioSelectionScoreFilterAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioSelectionScoreFilterAsset :
		IScenarioExtensionAsset
	{
		/// <summary>
		/// The type of ScenarioSelectionScoreFilterAsset.SelectionTypeFilter, which differs between games.
		/// </summary>
		/// <remarks>
		/// ScenarioSelectionType: 'ScenarioSelectionType' from Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union SelectionTypeFilterUnion(ScenarioSelectionType, Void);

		/// <remarks>
		/// SelectionTypeFilter: 'ScenarioSelectionType' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison, 'Void' in FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25, Morrison, none in FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		SelectionTypeFilterUnion SelectionTypeFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEntriesToPass: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint MaxEntriesToPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
