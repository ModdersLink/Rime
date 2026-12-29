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
	/// AIPerformanceDifficultySettingsData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAIPerformanceDifficultySettingsData :
		IEntityData
	{
		/// <remarks>
		/// Easy: 'PerformanceDifficultyProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SkillRange: { Min: 0.0, Max: 0.0 }, GlueRange: { Min: 0.0, Max: 0.0 } } in NFS12.<br/>
		/// </remarks>
		IPerformanceDifficultyProperties Easy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Normal: 'PerformanceDifficultyProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SkillRange: { Min: 0.0, Max: 0.0 }, GlueRange: { Min: 0.0, Max: 0.0 } } in NFS12.<br/>
		/// </remarks>
		IPerformanceDifficultyProperties Normal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hard: 'PerformanceDifficultyProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SkillRange: { Min: 0.0, Max: 0.0 }, GlueRange: { Min: 0.0, Max: 0.0 } } in NFS12.<br/>
		/// </remarks>
		IPerformanceDifficultyProperties Hard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expert: 'PerformanceDifficultyProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SkillRange: { Min: 0.0, Max: 0.0 }, GlueRange: { Min: 0.0, Max: 0.0 } } in NFS12.<br/>
		/// </remarks>
		IPerformanceDifficultyProperties Expert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleGlueToSkill: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool ScaleGlueToSkill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampToSkillRange: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool ClampToSkillRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
