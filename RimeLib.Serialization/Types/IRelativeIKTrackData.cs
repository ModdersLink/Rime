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
	/// RelativeIKTrackData, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIKTrackData :
		IANTLayerData
	{
		/// <remarks>
		/// ActorName: 'CString' in FC25, FC26, Morrison.<br/>
		/// Flags: LayoutImmutable in FC25, Morrison, none in FC26.<br/>
		/// Default: "" in FC25, FC26, Morrison.<br/>
		/// </remarks>
		string ActorName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeIKBinding: 'RelativeIKBinding' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRelativeIKBinding? RelativeIKBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RikActorControllerAssetRef: 'AntRef' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// Default: { AssetRef: null } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntRef RikActorControllerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'RelativeIKTrackKeyframe[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<IRelativeIKTrackKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'TimelineTrackData[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<ITimelineTrackData?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipEndRule: 'ANTClipEndRule' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 3 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		ANTClipEndRule ClipEndRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
