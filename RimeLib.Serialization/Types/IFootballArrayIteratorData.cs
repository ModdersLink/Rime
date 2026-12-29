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
	/// FootballArrayIteratorData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballArrayIteratorData :
		IFootballRefArrayData
	{
		/// <remarks>
		/// MaxItemsPerFrame: 'PlatformScalableInt' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Default: -1, Ios: -1, Ps5: -1, Nx: -1, Ps4: -1, Xbsx: -1, Linux: -1, Xb1: -1, Android: -1, Osx: -1 } in Madden25, { Ios: -1, Default: -1, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableInt MaxItemsPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManualIteration: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ManualIteration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
