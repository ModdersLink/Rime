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
	/// AutoFadeSegment, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAutoFadeSegment :
		IDataContainer
	{
		/// <remarks>
		/// SegmentStart: 'AutoFadeSegmentBookend' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAutoFadeSegmentBookend? SegmentStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentEnd: 'AutoFadeSegmentBookend' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAutoFadeSegmentBookend? SegmentEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoFadeDuration: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float AutoFadeDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeSegmentId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint FadeSegmentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
