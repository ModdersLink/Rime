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
	/// DiceTransformLayerData, declared in Casablanca, Glacier, Kingston, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
	/// Default of TransformLayerData.Blendtype: 0 in Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IDiceTransformLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// TransformationsTrack: 'DiceTransformTrackData' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		IDiceTransformTrackData? TransformationsTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
