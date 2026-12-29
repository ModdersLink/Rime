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
	/// AttribSchema_gp_goalkeeper_line_of_sight, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttribSchema_gp_goalkeeper_line_of_sight :
		IAttribSchema
	{
		/// <remarks>
		/// GKLineOfSightPositioningAdjustment: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? GKLineOfSightPositioningAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GKLineOfSightDelayedReaction: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? GKLineOfSightDelayedReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
