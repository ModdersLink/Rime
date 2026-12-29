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
	/// PamReplayRecordingComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamReplayRecordingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// TrailBone: 'BoneNameId' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { BoneId: 0 } in Pamplona.<br/>
		/// </remarks>
		IBoneNameId TrailBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecordingBones: 'BoneNameId[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBoneNameId> RecordingBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationBones: 'BoneNameId[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBoneNameId> TranslationBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonAsset: 'SkeletonAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ISkeletonAsset? SkeletonAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
