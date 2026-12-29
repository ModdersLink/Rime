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
	/// BinauralObjectNodeData, declared in Casablanca, Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom.<br/>
	/// </remarks>
	public interface IBinauralObjectNodeData :
		IObjectNodeData
	{
		/// <remarks>
		/// BinauralMaster: 'SoundBusData' in Casablanca, Incom.<br/>
		/// Flags: none in Casablanca, Incom.<br/>
		/// </remarks>
		ISoundBusData? BinauralMaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanningMethod: 'PanningMethod' in Casablanca, Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom.<br/>
		/// Default: 0 in Casablanca, Incom.<br/>
		/// </remarks>
		PanningMethod PanningMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StereoHandling: 'StereoHandling' in Casablanca, Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom.<br/>
		/// Default: 0 in Casablanca, Incom.<br/>
		/// </remarks>
		StereoHandling StereoHandling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LcrHandling: 'LcrHandling' in Casablanca, Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom.<br/>
		/// Default: 0 in Casablanca, Incom.<br/>
		/// </remarks>
		LcrHandling LcrHandling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainSendPlugin: 'SoundGraphPluginRef' in Casablanca, Incom.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Incom.<br/>
		/// </remarks>
		ISoundGraphPluginRef MainSendPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
