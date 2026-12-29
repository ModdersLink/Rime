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
	/// BWTweakableFloatProvider, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWTweakableFloatProvider :
		ICSMFloatProvider
	{
		/// <remarks>
		/// DefaultProvider: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? DefaultProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowOverride: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool AllowOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
