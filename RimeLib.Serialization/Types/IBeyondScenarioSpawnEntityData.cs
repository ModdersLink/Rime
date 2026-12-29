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
	/// BeyondScenarioSpawnEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of DynamicContentSpawnEntityData.InitialAutoSpawn: false in Beyond.<br/>
	/// Default of DynamicContentSpawnEntityData.UseTransformAsSpawnLocation: false in Beyond.<br/>
	/// Default of DynamicContentSpawnEntityData.SpawnsOccupyLocations: true in Beyond.<br/>
	/// </remarks>
	public interface IBeyondScenarioSpawnEntityData :
		IDynamicContentSpawnEntityData
	{
		/// <remarks>
		/// AdditionalAnchorConditions: 'AnchorConditions' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { RequiredMarkupVolumesTags: null, RequiredAnchorTags: null, ExcludedAnchorTags: null, ExcludedMarkupVolumesTags: null, SubLevelHash: 0, SearchType: 0 } in Beyond.<br/>
		/// </remarks>
		IAnchorConditions AdditionalAnchorConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntroActionState: 'IntroActionState' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntroActionState? IntroActionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePlayerAsSearchCenter: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UsePlayerAsSearchCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Override: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool Override
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnVisible: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool SpawnVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
