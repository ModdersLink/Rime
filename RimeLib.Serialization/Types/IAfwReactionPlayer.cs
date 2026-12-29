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
	/// AfwReactionPlayer, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of AfwCrowdPlayer.PlayerType: 1 in FC25, FC26.<br/>
	/// </remarks>
	public interface IAfwReactionPlayer :
		IAfwCrowdPlayer
	{
		/// <remarks>
		/// TargetPatchName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string TargetPatchName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
