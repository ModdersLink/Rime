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
	/// PamPlayerCameraTransformLayerData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// Default of TransformLayerData.Blendtype: 0 in Pamplona.<br/>
	/// </remarks>
	public interface IPamPlayerCameraTransformLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// CharacterEntityTrack: 'EntityTrackBaseData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IEntityTrackBaseData? CharacterEntityTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyFrostEdCamera180Flip: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool ApplyFrostEdCamera180Flip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
