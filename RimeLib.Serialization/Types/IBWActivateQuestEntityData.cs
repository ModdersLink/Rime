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
	/// BWActivateQuestEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWActivateQuestEntityData :
		IEntityData
	{
		/// <remarks>
		/// Movie: 'TransitionMovieReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MovieId: 0 } in Morrison.<br/>
		/// </remarks>
		ITransitionMovieReference Movie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowLoadScene: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AllowLoadScene
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
