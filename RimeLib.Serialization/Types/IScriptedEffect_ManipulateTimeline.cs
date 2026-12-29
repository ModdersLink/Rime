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
	/// ScriptedEffect_ManipulateTimeline, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IScriptedEffect_ManipulateTimeline :
		IScriptedEffect
	{
		/// <remarks>
		/// Timelines: 'ManipulateTimelineSpecifier[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ManipulateTimelineSpecifier> Timelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
