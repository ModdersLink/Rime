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
	/// LoadScreenData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILoadScreenData :
		IDataContainer
	{
		/// <remarks>
		/// LevelID: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string LevelID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behavior: 'LoadScreenBehavior' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { BackgroundTexture: null, Tips: null, Movie: null, MaxLoadTime: 90.0, UseMovie: false, LoopMovie: false, CloseWhenFinishedLoading: true, CloseWhenMovieFinishes: true, NeedsLoadingBar: true } in Contact.<br/>
		/// </remarks>
		ILoadScreenBehavior Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraLoadData: 'LoadScreenBehavior[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILoadScreenBehavior> ExtraLoadData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
