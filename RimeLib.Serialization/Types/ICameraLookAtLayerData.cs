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
	/// CameraLookAtLayerData, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface ICameraLookAtLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// LookAtTransformTrack: 'LayeredTransformTrackData' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		ILayeredTransformTrackData? LookAtTransformTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
