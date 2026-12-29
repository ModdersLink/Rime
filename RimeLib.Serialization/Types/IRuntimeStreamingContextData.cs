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
	/// RuntimeStreamingContextData, declared in FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRuntimeStreamingContextData
	{
		/// <summary>
		/// The type of RuntimeStreamingContextData.SkipMipBeforeStreaming, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC26.<br/>
		/// int: 'Int32' from Madden25, Madden26.<br/>
		/// </remarks>
		public union SkipMipBeforeStreamingUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of RuntimeStreamingContextData.SkipMipBeforeForceLoading, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC26.<br/>
		/// int: 'Int32' from Madden25, Madden26.<br/>
		/// </remarks>
		public union SkipMipBeforeForceLoadingUnion(IPlatformScalableInt, int);

		/// <remarks>
		/// Context: 'RuntimeStreamingContext' in FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IRuntimeStreamingContext? Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipMipBeforeStreaming: 'PlatformScalableInt' in FC26, 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: { Ios: -1, Default: -1, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in FC26, -1 in Madden25, Madden26.<br/>
		/// </remarks>
		SkipMipBeforeStreamingUnion SkipMipBeforeStreaming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipMipBeforeForceLoading: 'PlatformScalableInt' in FC26, 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: { Ios: -1, Default: -1, Xbsx: -1, Osx: -1, Xb1: -1, Ps5: -1, Sprout: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in FC26, -1 in Madden25, Madden26.<br/>
		/// </remarks>
		SkipMipBeforeForceLoadingUnion SkipMipBeforeForceLoading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMip: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		int ForceMip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
