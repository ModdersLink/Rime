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
	/// PamLookAtTrackData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamLookAtTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// LookAtWeight: 'FloatTrackData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IFloatTrackData? LookAtWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtTransform: 'LayeredTransformTrackData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ILayeredTransformTrackData? LookAtTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusWeight: 'FloatTrackData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IFloatTrackData? FocusWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusPoint: 'LayeredTransformTrackData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ILayeredTransformTrackData? FocusPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
