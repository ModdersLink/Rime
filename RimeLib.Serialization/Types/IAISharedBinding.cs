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
	/// AISharedBinding, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Incom, Walrus, ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IAISharedBinding
	{
		/// <remarks>
		/// RelativeAim: 'AntRef' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IAntRef RelativeAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredSteering: 'AntRef' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IAntRef DesiredSteering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
