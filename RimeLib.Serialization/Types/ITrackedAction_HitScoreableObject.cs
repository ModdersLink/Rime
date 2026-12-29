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
	/// TrackedAction_HitScoreableObject, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITrackedAction_HitScoreableObject :
		ITrackedAction_NOSAction
	{
		/// <remarks>
		/// ObjectToHit: 'ScoreableObjectAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IScoreableObjectAsset? ObjectToHit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
