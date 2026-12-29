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
	/// BannerLiveryComponentData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IBannerLiveryComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// LiverySettings: 'LiveryRendererSettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { MaterialNameFilter: null, RemapLiveryAndDecalsRgbClearValue: 1.0, IntermediateTextureWidth: 4096, BakedTextureWidth: 2048, BakedTextureHeight: 2048, IntermediateTextureHeight: 4096 } in Excalibur.<br/>
		/// </remarks>
		ILiveryRendererSettings LiverySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachPoints: 'LiveryAttachPoint[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILiveryAttachPoint> AttachPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
