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
	/// BasicOutputNodeConfigData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBasicOutputNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// AdditionalSends: 'AdditionalSendConfigData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAdditionalSendConfigData?> AdditionalSends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MixGroup: 'MixGroup' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IMixGroup? MixGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
