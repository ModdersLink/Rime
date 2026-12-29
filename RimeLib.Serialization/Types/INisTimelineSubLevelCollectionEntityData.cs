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
	/// NisTimelineSubLevelCollectionEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface INisTimelineSubLevelCollectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// SubLevelRefs: 'SubWorldReferenceObjectData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ISubWorldReferenceObjectData?> SubLevelRefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.1 in FC25, FC26.<br/>
		/// </remarks>
		float TransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
