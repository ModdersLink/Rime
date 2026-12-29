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
	/// IncomExplosionEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomExplosionEntityData :
		IExplosionEntityData
	{
		/// <remarks>
		/// Config: 'IncomExplosionData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomExplosionData? Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CockpitShakeFeedbackConfig: 'StarshipCockpitExplosionMotionFeedbackParamsConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipCockpitExplosionMotionFeedbackParamsConfig? CockpitShakeFeedbackConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
