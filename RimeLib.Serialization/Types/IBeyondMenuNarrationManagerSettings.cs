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
	/// BeyondMenuNarrationManagerSettings, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondMenuNarrationManagerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Config: 'BeyondMenuNarrationManagerConfigAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondMenuNarrationManagerConfigAsset? Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVolume: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.75 in Beyond.<br/>
		/// </remarks>
		float DefaultVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
