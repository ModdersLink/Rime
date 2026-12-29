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
	/// ReactionData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IReactionData
	{
		/// <remarks>
		/// SyncData: 'ReactionSyncData' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { MaxOffset: 0.0, FramesCount: 0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IReactionSyncData SyncData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reaction: 'ReactionType' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ReactionType Reaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
