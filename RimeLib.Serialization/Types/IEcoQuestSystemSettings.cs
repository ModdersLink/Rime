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
	/// EcoQuestSystemSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoQuestSystemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// FilterCategoryDefinitions: 'DebugCheckpointFilter[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDebugCheckpointFilter> FilterCategoryDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSetPresetProperties: 'DebugSkipAutoSetPreset[]' in Morrison.<br/>
		/// Flags: Homogeneous in Morrison.<br/>
		/// </remarks>
		IList<IDebugSkipAutoSetPreset> AutoSetPresetProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalQuestSkipSideContent: 'GlobalDebugSkipSideContent[]' in Morrison.<br/>
		/// Flags: Homogeneous in Morrison.<br/>
		/// </remarks>
		IList<IGlobalDebugSkipSideContent> GlobalQuestSkipSideContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterList: 'DesignerEnumeration' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDesignerEnumeration? FilterList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalQuestSkipList: 'DesignerEnumeration' in Morrison.<br/>
		/// Flags: Homogeneous in Morrison.<br/>
		/// </remarks>
		IDesignerEnumeration? GlobalQuestSkipList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyAct1: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OnlyAct1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
