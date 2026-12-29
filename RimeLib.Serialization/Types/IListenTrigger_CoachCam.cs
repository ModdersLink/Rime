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
	/// ListenTrigger_CoachCam, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 19 in Madden25, 21 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_CoachCam :
		IListenTrigger
	{
		/// <remarks>
		/// PlayArtViewSelection: 'PlayArtViewEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		PlayArtViewEnum PlayArtViewSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
