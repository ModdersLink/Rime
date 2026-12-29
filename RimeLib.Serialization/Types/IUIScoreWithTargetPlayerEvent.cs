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
	/// UIScoreWithTargetPlayerEvent, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IUIScoreWithTargetPlayerEvent :
		IUIGameEvent
	{
		/// <remarks>
		/// Score: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int Score
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreType: 'UIScoreMetaData' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IUIScoreMetaData? ScoreType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPlayerName: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string TargetPlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
