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
	/// BWActivityComponentData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWActivityComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// GameData: 'BWActivityGameComponentData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWActivityGameComponentData? GameData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivityTagPresets: 'BWActivityEntityTagPresetsData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWActivityEntityTagPresetsData? ActivityTagPresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MilestoneAssetCollections: 'BWActivityMilestoneAssetList[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWActivityMilestoneAssetList?> MilestoneAssetCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
