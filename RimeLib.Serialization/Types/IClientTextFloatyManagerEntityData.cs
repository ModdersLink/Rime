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
	/// ClientTextFloatyManagerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IClientTextFloatyManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// TextFloatySettings: 'TextFloatySetting[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ITextFloatySetting> TextFloatySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlapDelaySec: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.1 in DAI.<br/>
		/// </remarks>
		float OverlapDelaySec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutoffDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 50.0 in DAI.<br/>
		/// </remarks>
		float CutoffDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
